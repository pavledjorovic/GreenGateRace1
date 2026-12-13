using Domen;
using GreenGateRace1.Servisi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{
    [Authorize]
    public class ProfilController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly UserManager<Korisnik> userManager;
        private readonly FajlServis fajlServis;

        public ProfilController(
            IJedinicaPosla jedinicaPosla,
            UserManager<Korisnik> userManager,
             FajlServis fajlServis)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.userManager = userManager;
            this.fajlServis = fajlServis;
        }


        public async Task<IActionResult> Index()
        {
            var korisnik = await userManager.GetUserAsync(User);
            if (korisnik == null)
                return NotFound();

            var prijave = jedinicaPosla.PrijavaRepozitorijum
                .VratiZaTrkaca(korisnik.Id)
                .ToList();

            var poredjenja = IzracunajPoredjenja(prijave);

            var model = new Models.Profil.ProfilViewModel
            {
                Ime = korisnik.Ime,
                Prezime = korisnik.Prezime,
                Email = korisnik.Email ?? "",
                Grad = korisnik.Grad,
                Tim = korisnik.Tim,
                DatumRodjenja = korisnik.DatumRodjenja,
                DatumRegistracije = korisnik.DatumRegistracije,
                Bedzevi = IzracunajBedzeve(korisnik, prijave, poredjenja),
                Poredjenja = poredjenja,
                Rang = Models.Profil.Rang.OdrediRang(prijave.Count(p => p.Rezultat != null && p.Rezultat.Zavrsio)),
                SledeciRang = Models.Profil.Rang.SledeciRang(prijave.Count(p => p.Rezultat != null && p.Rezultat.Zavrsio)),
                Slika=korisnik.Slika,
                ImaAktivanZahtev = jedinicaPosla.ZahtevOrganizatoraRepozitorijum.ImaAktivanZahtev(korisnik.Id),

                UkupnoTrka = prijave.Count(p =>
                    p.Rezultat != null && p.Rezultat.Zavrsio),
                NadolazeceTrke = prijave.Count(p =>
                    p.Status != StatusPrijave.Otkazana &&
                    p.Kategorija?.Dogadjaj != null &&
                    p.Kategorija.Dogadjaj.DatumOdrzavanja > DateTime.Now),
                UkupnoKilometara = prijave
                    .Where(p => p.Rezultat != null && p.Rezultat.Zavrsio)
                    .Sum(p => p.Kategorija?.Distanca ?? 0),

                Prijave = prijave.Select(p => new Models.Prijava.MojaPrijavaViewModel
                {
                    PrijavaID = p.PrijavaID,
                    DogadjajID = p.Kategorija?.DogadjajID ?? 0,
                    NazivDogadjaja = p.Kategorija?.Dogadjaj?.Naziv ?? "",
                    NazivKategorije = p.Kategorija?.Naziv ?? "",
                    Distanca = p.Kategorija?.Distanca ?? 0,
                    Lokacija = p.Kategorija?.Dogadjaj?.Lokacija ?? "",
                    DatumTrke = p.Kategorija?.Dogadjaj?.DatumOdrzavanja ?? DateTime.MinValue,
                    DatumPrijave = p.DatumPrijave,
                    IznosKotizacije = p.IznosKotizacije,
                    Status = p.Status,
                    StatusPlacanja = p.StatusPlacanja,
                    StartniBroj = p.StartniBroj,
                    BrojeviKonacni=p.Kategorija?.Dogadjaj?.BrojeviKonacni ??false,
                    //DNF nema vreme ni plasman
                    VremeFormatiran = p.Rezultat == null ? null
                        : p.Rezultat.Zavrsio ? p.Rezultat.VremeFormatiran : "DNF",
                    Plasman = p.Rezultat?.Zavrsio == true ? p.Rezultat.Plasman : null
                }).ToList()
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> PromeniSliku(IFormFile? slika) //fajl mozda nije poslat
        {
            var korisnik = await userManager.GetUserAsync(User);
            if (korisnik == null) return NotFound();

            var greska = fajlServis.Proveri(slika);
            if (greska != null)
            {
                TempData["Greska"] = greska;
                return RedirectToAction("Index");
            }

            if (slika != null && slika.Length > 0)
            {
                string? staraSlika = korisnik.Slika;
                korisnik.Slika = await fajlServis.SacuvajSlikuAsync(slika, "korisnici");
                var rezultat = await userManager.UpdateAsync(korisnik);

                if (rezultat.Succeeded)
                    fajlServis.ObrisiSliku(staraSlika);  //stara se brise tek posle uspesnog upisa
                else
                {
                    fajlServis.ObrisiSliku(korisnik.Slika);   //nova nije upisana, brisemo je
                    TempData["Greska"] = "Slika nije sačuvana. Pokušajte ponovo.";
                }
            }

            return RedirectToAction("Index");
        }
        private List<Models.Profil.Bedz> IzracunajBedzeve(
              Korisnik korisnik,
              List<Prijava> prijave,
              List<Models.Profil.PoredjenjeTrke> poredjenja)
        {
            bool imaPobedu = prijave.Any(p => p.Rezultat != null && p.Rezultat.PlasmanPola == 1);
            bool imaPodijum = prijave.Any(p => p.Rezultat != null &&
                                                p.Rezultat.PlasmanPola.HasValue &&
                                                p.Rezultat.PlasmanPola <= 3);
            var tipovi = prijave
                .Where(p => p.Rezultat != null && p.Rezultat.Zavrsio)
                .Select(p => p.Kategorija?.Dogadjaj?.TipTrke)
                .Distinct()
                .Count();

            bool deoTima = !string.IsNullOrWhiteSpace(korisnik.Tim);

            bool imaNapredak = poredjenja.Any(pt =>
                pt.Izdanja.Any(iz => iz.RazlikaVreme.HasValue && iz.RazlikaVreme.Value < TimeSpan.Zero));

            bool imaTop10 = prijave.Any(p =>
            {
                if (p.Rezultat == null || !p.Rezultat.Zavrsio || !p.Rezultat.PlasmanPola.HasValue)
                    return false;

                var rezultatiKategorije = jedinicaPosla.RezultatRepozitorijum
                    .VratiZaKategoriju(p.KategorijaID)
                    .Where(r => r.Prijava != null && r.Prijava.Trkac != null &&
                                r.Prijava.Trkac.Pol == korisnik.Pol)
                    .ToList();

                int ukupno = rezultatiKategorije.Count;
                if (ukupno < 5) return false;

                int prag = (int)Math.Ceiling(ukupno * 0.10);
                return p.Rezultat.PlasmanPola.Value <= prag;
            });

            return new List<Models.Profil.Bedz>
    {
                 new() { Naziv = "Na podijumu", Ikonica = "🥉",
                         Opis = "Osvojio mesto na podijumu (top 3)",
                         Osvojen = imaPodijum },
                 new() { Naziv = "Šampion", Ikonica = "🥇",
                         Opis = "Pobedio u svojoj kategoriji",
                         Osvojen = imaPobedu },
                 new() { Naziv = "Top 10%", Ikonica = "🎯",
                         Opis = "Plasman u top 10% svoje kategorije (po polu)",
                         Osvojen = imaTop10 },
                 new() { Naziv = "Svestran", Ikonica = "🌍",
                         Opis = "Trčao 3 različita tipa trke",
                         Osvojen = tipovi >= 3 },
                 new() { Naziv = "Deo tima", Ikonica = "👥",
                         Opis = "Deo trkačkog tima",
                         Osvojen = deoTima },
                 new() { Naziv = "Napredak", Ikonica = "📈",
                         Opis = "Poboljšao vreme na istoj trci u odnosu na prethodnu godinu",
                         Osvojen = imaNapredak },
       
                    //Ideja da trkac dobije broj bodova za 1., 2., 3. mesto i
                    //tako se bodovi sabiraju u ukupni plasman,
                    //njegov licni skor kao ATP tabela u tenisu
             };
        }
        private List<Models.Profil.PoredjenjeTrke> IzracunajPoredjenja(List<Prijava> prijave)
        {
            // Uzmi samo zavrsene trke sa rezultatom
            var zavrsene = prijave
                .Where(p => p.Rezultat != null && p.Rezultat.Zavrsio &&
                            p.Kategorija?.Dogadjaj != null)
                .Select(p => new
                {
                    Naziv = p.Kategorija!.Dogadjaj!.Naziv,
                    Distanca = p.Kategorija.Distanca,
                    Datum = p.Kategorija.Dogadjaj.DatumOdrzavanja,
                    Rezultat = p.Rezultat!
                })
                .ToList();

            var poredjenja = new List<Models.Profil.PoredjenjeTrke>();

            // Grupiši po nazivu trke
            foreach (var grupa in zavrsene.GroupBy(z => z.Naziv))
            {
                // Unutar iste trke, grupiši po sličnoj distanci (±2km)
                var stavke = grupa.OrderBy(z => z.Datum).ToList();
                var iskorisceni = new bool[stavke.Count];

                for (int i = 0; i < stavke.Count; i++)
                {
                    if (iskorisceni[i]) continue;

                    var slicne = new List<int> { i };
                    for (int j = i + 1; j < stavke.Count; j++)
                    {
                        if (!iskorisceni[j] &&
                            Math.Abs(stavke[j].Distanca - stavke[i].Distanca) <= 2)
                        {
                            slicne.Add(j);
                        }
                    }

                    // Poredjenje ima smisla samo ako ima 2+ izdanja
                    if (slicne.Count < 2) continue;

                    var poredjenje = new Models.Profil.PoredjenjeTrke
                    {
                        NazivTrke = stavke[i].Naziv,
                        Distanca = stavke[i].Distanca
                    };

                    Models.Profil.IzdanjeTrke? prethodno = null;
                    foreach (var idx in slicne)
                    {
                        iskorisceni[idx] = true;
                        var s = stavke[idx];

                        var izdanje = new Models.Profil.IzdanjeTrke
                        {
                            Godina = s.Datum.Year,
                            Datum = s.Datum,
                            Vreme = s.Rezultat.Vreme,
                            VremeFormatiran = s.Rezultat.VremeFormatiran,
                            Plasman = s.Rezultat.Plasman,
                            PlasmanPola = s.Rezultat.PlasmanPola
                        };

                        if (prethodno != null)
                        {
                            izdanje.RazlikaVreme = izdanje.Vreme - prethodno.Vreme;
                            izdanje.RazlikaPlasman = izdanje.Plasman - prethodno.Plasman;
                        }

                        poredjenje.Izdanja.Add(izdanje);
                        prethodno = izdanje;
                    }

                    poredjenja.Add(poredjenje);
                }
            }

            return poredjenja;
        }
    }
}
