using GreenGateRace1.Servisi;
using ClosedXML.Excel;
using Domen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{
    public class RezultatController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly VlasnistvoServis vlasnistvo;

        public RezultatController(IJedinicaPosla jedinicaPosla, VlasnistvoServis vlasnistvo)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.vlasnistvo = vlasnistvo;
        }

        // GET: /Rezultat/Uvezi?dogadjajId=5
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Uvezi(int dogadjajId)
        {
            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum.Vrati(dogadjajId);
            if (dogadjaj == null) return NotFound();
            if (!vlasnistvo.MozeUpravljati(dogadjajId, User))
                return Forbid();

            ViewBag.DogadjajID = dogadjajId;
            ViewBag.NazivDogadjaja = dogadjaj.Naziv;
            return View();
        }

        // POST: /Rezultat/Uvezi
        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Uvezi(int dogadjajId, IFormFile fajl)
        {
            if (!vlasnistvo.MozeUpravljati(dogadjajId, User))
                return Forbid();

            if (fajl == null || fajl.Length == 0)
            {
                TempData["Greska"] = "Niste izabrali fajl.";
                return RedirectToAction("Uvezi", new { dogadjajId });
            }

            // Ucitaj sve prijave dogadjaja (sa trkacima)
            var prijave = jedinicaPosla.PrijavaRepozitorijum
                .VratiZaDogadjaj(dogadjajId)
                .Where(p => p.Status != StatusPrijave.Otkazana)
                .ToList();

            var parsirani = new List<(string Email, string VremeTekst)>();

            try
            {
                if (fajl.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                    parsirani = ParsirajCsv(fajl);
                else if (fajl.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    parsirani = ParsirajExcel(fajl);
                else
                {
                    TempData["Greska"] = "Podržani formati su .csv i .xlsx";
                    return RedirectToAction("Uvezi", new { dogadjajId });
                }
            }
            catch (Exception ex)
            {
                TempData["Greska"] = $"Greška pri čitanju fajla: {ex.Message}";
                return RedirectToAction("Uvezi", new { dogadjajId });
            }

            int uspesno = 0;
            int azurirano = 0;
            var neuspesni = new List<string>();
            var obradjene = new HashSet<int>();   //jedna prijava = najvise jedan red u fajlu

            foreach (var (email, vremeTekst) in parsirani)
            {
                var prijava = prijave.FirstOrDefault(p =>
                    p.Trkac?.Email?.Equals(email, StringComparison.OrdinalIgnoreCase) == true);

                if (prijava == null)
                {
                    neuspesni.Add($"{email} - nije pronađena prijava");
                    continue;
                }

                //preskoci ako kotizacija nije plaćena
                if (prijava.StatusPlacanja != StatusPlacanja.Placeno)
                {
                    neuspesni.Add($"{email} - kotizacija nije plaćena");
                    continue;
                }

                //isti email dvaput u fajlu
                if (!obradjene.Add(prijava.PrijavaID))
                {
                    neuspesni.Add($"{email} - email se ponavlja u fajlu");
                    continue;
                }

                bool jeDnf = vremeTekst.Trim().Equals("DNF", StringComparison.OrdinalIgnoreCase);
                TimeSpan vreme = TimeSpan.Zero;

                if (!jeDnf && !PokusajParsirajVreme(vremeTekst, out vreme))
                {
                    neuspesni.Add($"{email} - neispravno vreme '{vremeTekst}'");
                    continue;
                }

                //ponovni uvoz ispravlja postojeci rezultat umesto da pravi drugi
                if (prijava.Rezultat != null)
                {
                    prijava.Rezultat.Vreme = vreme;
                    prijava.Rezultat.Zavrsio = !jeDnf;
                    prijava.Rezultat.Napomena = jeDnf ? "DNF" : null;
                    //plasmani se racunaju iznova u IzracunajPlasmane
                    prijava.Rezultat.Plasman = 0;
                    prijava.Rezultat.PlasmanPola = null;
                    jedinicaPosla.RezultatRepozitorijum.Izmeni(prijava.Rezultat);
                    azurirano++;
                    continue;
                }

                var rezultat = new Rezultat
                {
                    PrijavaID = prijava.PrijavaID,
                    Vreme = vreme,
                    Zavrsio = !jeDnf,
                    Plasman = 0,
                    Napomena = jeDnf ? "DNF" : null
                };

                jedinicaPosla.RezultatRepozitorijum.Dodaj(rezultat);
                uspesno++;
            }

            jedinicaPosla.SacuvajPromene();

            // Preracunaj plasmane za sve kategorije dogadjaja
            IzracunajPlasmane(dogadjajId);

            TempData["Uspeh"] = $"Uvezeno {uspesno} novih, ažurirano {azurirano} rezultata." +
     (neuspesni.Any() ? $" Preskočeno: {string.Join("; ", neuspesni)}" : "");

            return RedirectToAction("RangLista", new { dogadjajId });
        }

        // GET: /Rezultat/RangLista?dogadjajId=5 - JAVNO
        public IActionResult RangLista(int dogadjajId)
        {
            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.Prijave)
                        .ThenInclude(p => p.Rezultat)
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.Prijave)
                        .ThenInclude(p => p.Trkac)
                .FirstOrDefault(d => d.DogadjajID == dogadjajId);

            if (dogadjaj == null) return NotFound();

            return View(dogadjaj);
        }

        //            pomocne metode 

        private List<(string, string)> ParsirajCsv(IFormFile fajl)
        {
            var rezultat = new List<(string, string)>();
            using var reader = new StreamReader(fajl.OpenReadStream());
            string? linija;
            bool prviRed = true;

            while ((linija = reader.ReadLine()) != null)
            {
                if (prviRed) { prviRed = false; continue; } // preskoci header
                var delovi = linija.Split(',', ';');
                if (delovi.Length >= 2)
                    rezultat.Add((delovi[0].Trim(), delovi[1].Trim()));
            }
            return rezultat;
        }

        private List<(string, string)> ParsirajExcel(IFormFile fajl)
        {
            var rezultat = new List<(string, string)>();
            using var stream = fajl.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var sheet = workbook.Worksheet(1);

            foreach (var red in sheet.RowsUsed().Skip(1)) // preskoci header
            {
                string email = red.Cell(1).GetString().Trim();
                string vreme = red.Cell(2).GetString().Trim();
                if (!string.IsNullOrEmpty(email))
                    rezultat.Add((email, vreme));
            }
            return rezultat;
        }

        private bool PokusajParsirajVreme(string tekst, out TimeSpan vreme)
        {
            vreme = TimeSpan.Zero;

            // Formati: h:mm:ss ili mm:ss
            var delovi = tekst.Trim().Split(':');
            if (delovi.Length != 2 && delovi.Length != 3)
                return false;

            var brojevi = new int[delovi.Length];
            for (int i = 0; i < delovi.Length; i++)
            {
                //NumberStyles.None: samo cifre, bez minusa, plusa i razmaka
                if (!int.TryParse(delovi[i], System.Globalization.NumberStyles.None,
                        System.Globalization.CultureInfo.InvariantCulture, out brojevi[i]))
                    return false;
            }

            int sati = delovi.Length == 3 ? brojevi[0] : 0;
            int minuti = brojevi[^2];     // pretposlednji deo
            int sekunde = brojevi[^1];    // poslednji deo

            if (minuti > 59 || sekunde > 59 || sati > 99)
                return false;

            vreme = new TimeSpan(sati, minuti, sekunde);
            return vreme > TimeSpan.Zero;   // 0:00 nije validno vreme
        }

        private void IzracunajPlasmane(int dogadjajId)
        {
            var kategorije = jedinicaPosla.KategorijaRepozitorijum
                .VratiZaDogadjaj(dogadjajId)
                .ToList();

            foreach (var kategorija in kategorije)
            {
                var rezultati = jedinicaPosla.RezultatRepozitorijum
                    .VratiZaKategoriju(kategorija.KategorijaID)
                    .ToList();

                //DNF nema plasman: vreme mu je 0:00:00, pa bi inace bio prvi
                foreach (var r in rezultati.Where(r => !r.Zavrsio))
                {
                    r.Plasman = 0;
                    r.PlasmanPola = null;
                    jedinicaPosla.RezultatRepozitorijum.Izmeni(r);
                }

                //plasman dobijaju samo oni koji su zavrsili trku
                var zavrsili = rezultati.Where(r => r.Zavrsio).ToList();

                //ukupan plasman
                int plasman = 1;
                foreach (var r in zavrsili.OrderBy(r => r.Vreme))
                {
                    r.Plasman = plasman++;
                    jedinicaPosla.RezultatRepozitorijum.Izmeni(r);
                }

                //plasman po polu
                foreach (var polGrupa in zavrsili.GroupBy(r => r.Prijava?.Trkac?.Pol))
                {
                    int plasmanPol = 1;
                    foreach (var r in polGrupa.OrderBy(r => r.Vreme))
                    {
                        r.PlasmanPola = plasmanPol++;
                        jedinicaPosla.RezultatRepozitorijum.Izmeni(r);
                    }
                }
            }

            jedinicaPosla.SacuvajPromene();
        }
    }

    // ClosedXML za citanje excel fajlova
    // CSV parsirao rucno
}
