using Domen;
using GreenGateRace1.Models.Dogadjaj;
using GreenGateRace1.Models.Kategorije;
using GreenGateRace1.Servisi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{
    public class DogadjajController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly UserManager<Korisnik> userManager;
        private readonly FajlServis fajlServis;
        private readonly VlasnistvoServis vlasnistvo;

        public DogadjajController(
            IJedinicaPosla jedinicaPosla,
            UserManager<Korisnik> userManager,
            FajlServis fajlServis,
            VlasnistvoServis vlasnistvo)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.userManager = userManager;
            this.fajlServis = fajlServis;
            this.vlasnistvo = vlasnistvo;
        }

        private static readonly string[] Meseci =
            {
               "Januar", "Februar", "Mart", "April", "Maj", "Jun",
               "Jul", "Avgust", "Septembar", "Oktobar", "Novembar", "Decembar"
            };

        //GET:/Dogadjaj?tab=prosle&godina=2026&tip=Trail
        public IActionResult Index(string? tab, TipTrke? tip, int? godina)
        {
            DateTime danas = DateTime.Today;

            //otkazane trke se ne prikazuju ni u jednom tabu
            var sve = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Where(d => d.Status != StatusDogadjaja.Otkazan);

            //NADOLAZECE do kraja dana odrzavanja, filter po tipu, grupisano po mesecima
            var nadolazeceUpit = sve.Where(d => d.DatumOdrzavanja >= danas);
            if (tip.HasValue)
                nadolazeceUpit = nadolazeceUpit.Where(d => d.TipTrke == tip.Value);

            var nadolazece = nadolazeceUpit
                .OrderBy(d => d.DatumOdrzavanja)
                .ToList()   //PrijaveSuOtvorene je izracunato svojstvo, pa ide posle ToList
                .Select(d => new TrkaStavka
                {
                    DogadjajID = d.DogadjajID,
                    Naziv = d.Naziv,
                    Datum = d.DatumOdrzavanja,
                    Lokacija = d.Lokacija,
                    Tip = d.TipTrke,
                    Slika = d.Slika,
                    PrijaveSuOtvorene = d.PrijaveSuOtvorene,
                    RokPrijave = d.RokPrijave
                })
                .ToList();

            // prosle: datum je prosao, filter po godini
            var prosleUpit = sve.Where(d => d.DatumOdrzavanja < danas);

            var dostupneGodine = prosleUpit
                .Select(d => d.DatumOdrzavanja.Year)
                .Distinct()
                .OrderByDescending(g => g)
                .ToList();

            if (godina.HasValue)
                prosleUpit = prosleUpit.Where(d => d.DatumOdrzavanja.Year == godina.Value);

            var prosle = prosleUpit
                .OrderByDescending(d => d.DatumOdrzavanja)
                .Select(d => new TrkaStavka
                {
                    DogadjajID = d.DogadjajID,
                    Naziv = d.Naziv,
                    Datum = d.DatumOdrzavanja,
                    Lokacija = d.Lokacija,
                    Slika = d.Slika,
                    Tip = d.TipTrke,
                    ImaRezultate = d.Kategorije.Any(k => k.Prijave.Any(p => p.Rezultat != null))
                })
                .ToList();

            var model = new TrkeViewModel
            {
                Tab = tab == "prosle" ? "prosle" : "nadolazece",
                Tip = tip,
                Godina = godina,
                DostupneGodine = dostupneGodine,
                Nadolazece = nadolazece
                    .GroupBy(t => new { t.Datum.Year, t.Datum.Month })
                    .Select(g => new MesecGrupa
                    {
                        Naslov = $"{Meseci[g.Key.Month - 1]} {g.Key.Year}",
                        Trke = g.ToList()
                    })
                    .ToList(),
                Prosle = prosle
                    .GroupBy(t => t.Datum.Year)
                    .Select(g => new GodinaGrupa { Godina = g.Key, Trke = g.ToList() })
                    .ToList()
            };

            return View(model);
        }

        //GET:/Dogadjaj/Detalji/5
        public IActionResult Detalji(int id)
        {
            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Include(d => d.Organizator)
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.CenovniPeriodi)
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.Prijave)
                .FirstOrDefault(d => d.DogadjajID == id);

            if (dogadjaj == null)
                return NotFound();

            var model = new DogadjajDetaljiViewModel
            {
                DogadjajID = dogadjaj.DogadjajID,
                Naziv = dogadjaj.Naziv,
                Opis = dogadjaj.Opis,
                DatumOdrzavanja = dogadjaj.DatumOdrzavanja,
                RokPrijave = dogadjaj.RokPrijave,
                Lokacija = dogadjaj.Lokacija,
                TipTrke = dogadjaj.TipTrke,
                Status = dogadjaj.Status,
                OrganizatorImePrezime = dogadjaj.Organizator?.ImePrezime ?? "",
                Kategorije = dogadjaj.Kategorije.ToList(),
                KorisnikJeOrganizator = dogadjaj.OrganizatorID == userManager.GetUserId(User),
                MozeUpravljati = vlasnistvo.MozeUpravljati(dogadjaj.DogadjajID, User),
                Slika = dogadjaj.Slika,
                PrijaveSuOtvorene = dogadjaj.PrijaveSuOtvorene
            };

            return View(model);
        }

        //GET:/Dogadjaj/Kreiraj
        [Authorize(Roles = "Organizator,Admin")]
        public async Task<IActionResult> Kreiraj()
        {
            var preusmeri = await ProveriRacunAsync();
            if (preusmeri != null) return preusmeri;

            return View(new KreirajDogadjajViewModel
            {
                //desila se greska sa datumom
                DatumOdrzavanja = DateTime.Today.AddMonths(2),
                RokPrijave = DateTime.Today.AddMonths(1),
                PrvaKategorija = new KreirajKategorijuViewModel { PocetniStartniBroj = 1 }
            });
        }
        //POST:/Dogadjaj/Kreiraj
        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public async Task<IActionResult> Kreiraj(KreirajDogadjajViewModel model)
        {
            var preusmeri = await ProveriRacunAsync();
            if (preusmeri != null) return preusmeri;

            if (model.PrvaKategorija == null)
            {
                //zahtev poslat mimo forme, vracamo praznu kategoriju da se forma ispravno prikaze
                model.PrvaKategorija = new KreirajKategorijuViewModel { PocetniStartniBroj = 1 };
                ModelState.AddModelError(string.Empty, "Događaj mora imati bar jednu kategoriju.");
            }
            ProveriDatume(model, true);

            var greskaSlike = fajlServis.Proveri(model.SlikaFajl);
            if (greskaSlike != null)
                ModelState.AddModelError(nameof(model.SlikaFajl), greskaSlike);

            if (!ModelState.IsValid) return View(model);

            var dogadjaj = new Dogadjaj
            {
                Naziv = model.Naziv,
                Opis = model.Opis,
                DatumOdrzavanja = model.DatumOdrzavanja,
                RokPrijave = model.RokPrijave,
                Lokacija = model.Lokacija,
                TipTrke = model.TipTrke!.Value,
                OrganizatorID = userManager.GetUserId(User)!,
                DatumKreiranja = DateTime.Now,
                Status = StatusDogadjaja.Nadolazeci
            };

            var k = model.PrvaKategorija!;
            dogadjaj.Kategorije.Add(new Kategorija
            {
                Naziv = k.Naziv,
                Distanca = k.Distanca,
                Opis = k.Opis,
                Kotizacija = k.Kotizacija,
                MaksUcesnika = k.MaksUcesnika,
                PocetniStartniBroj = k.PocetniStartniBroj
            });

            if (model.SlikaFajl != null)
                dogadjaj.Slika = await fajlServis.SacuvajSlikuAsync(model.SlikaFajl, "dogadjaji");

            jedinicaPosla.DogadjajRepozitorijum.Dodaj(dogadjaj);
            jedinicaPosla.SacuvajPromene();

            return RedirectToAction("Detalji", new { id = dogadjaj.DogadjajID });
        }
        //GET:/Dogadjaj/Izmeni
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Izmeni(int id)
        {
            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum.Vrati(id);

            if (dogadjaj == null)
                return NotFound();

            if (!vlasnistvo.MozeUpravljati(id, User))
                return Forbid();

            var model = new KreirajDogadjajViewModel
            {
                Naziv = dogadjaj.Naziv,
                Opis = dogadjaj.Opis,
                DatumOdrzavanja = dogadjaj.DatumOdrzavanja,
                RokPrijave = dogadjaj.RokPrijave,
                Lokacija = dogadjaj.Lokacija,
                TipTrke = dogadjaj.TipTrke,
                TrenutnaSlika = dogadjaj.Slika
            };

            return View(model);
        }

        //POST:/Dogadjaj/Izmeni
        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public async Task<IActionResult> Izmeni(int id, KreirajDogadjajViewModel model)
        {
            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum.Vrati(id);
            if (dogadjaj == null) return NotFound();

            if (!vlasnistvo.MozeUpravljati(id, User))
                return Forbid();

            ProveriDatume(model, false);

            //posle konacnih brojeva rok prijave se ne sme pomerati
            if (dogadjaj.BrojeviKonacni && model.RokPrijave.Date != dogadjaj.RokPrijave.Date)
                ModelState.AddModelError(nameof(model.RokPrijave),
                    "Prijave su zatvorene i startni brojevi su konačni, pa se rok prijave više ne može menjati.");

            var greskaSlike = fajlServis.Proveri(model.SlikaFajl);
            if (greskaSlike != null)
                ModelState.AddModelError(nameof(model.SlikaFajl), greskaSlike);

            if (!ModelState.IsValid)
            {
                model.TrenutnaSlika = dogadjaj.Slika;   //da forma opet prikaze trenutnu sliku
                return View(model);
            }

            dogadjaj.Naziv = model.Naziv;
            dogadjaj.Opis = model.Opis;
            dogadjaj.DatumOdrzavanja = model.DatumOdrzavanja;
            dogadjaj.RokPrijave = model.RokPrijave;
            dogadjaj.Lokacija = model.Lokacija;
            dogadjaj.TipTrke = model.TipTrke!.Value;

            string? staraSlika = null;
            if (model.SlikaFajl != null)
            {
                staraSlika = dogadjaj.Slika;
                dogadjaj.Slika = await fajlServis.SacuvajSlikuAsync(model.SlikaFajl, "dogadjaji");
            }

            jedinicaPosla.DogadjajRepozitorijum.Izmeni(dogadjaj);
            jedinicaPosla.SacuvajPromene();

            //staru sliku brisemo tek kad je izmena sacuvana u bazi
            fajlServis.ObrisiSliku(staraSlika);

            return RedirectToAction("Detalji", new { id = dogadjaj.DogadjajID });
        }

        //POST:/Dogadjaj/Obrisi
        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Obrisi(int id)
        {
            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.Prijave)
                .FirstOrDefault(d => d.DogadjajID == id);

            if (dogadjaj == null)
                return NotFound();

            if (!vlasnistvo.MozeUpravljati(id, User))
                return Forbid();

            //blo koja prijava (i otkazana) znači da postoji istorija
            bool imaPrijava = dogadjaj.Kategorije.Any(k => k.Prijave.Any());

            if (imaPrijava)
            {
                TempData["Greska"] = "Događaj ima prijave i ne može se obrisati. Otkaži ga umesto toga.";
                return RedirectToAction("Detalji", new { id });
            }

            string? slika = dogadjaj.Slika;
            jedinicaPosla.DogadjajRepozitorijum.Obrisi(dogadjaj);
            jedinicaPosla.SacuvajPromene();
            fajlServis.ObrisiSliku(slika);   //slika se brise tek kad je brisanje uspelo

            return RedirectToAction("Index");
        }
        //POST:/Dogadjaj/Otkazi
        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Otkazi(int id)
        {
            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.Prijave)
                .FirstOrDefault(d => d.DogadjajID == id);

            if (dogadjaj == null)
                return NotFound();

            if (!vlasnistvo.MozeUpravljati(id, User))
                return Forbid();


            if (dogadjaj.Status == StatusDogadjaja.Otkazan)
            {
                TempData["Greska"] = "Događaj je već otkazan.";
                return RedirectToAction("Detalji", new { id });
            }
            if (dogadjaj.Status == StatusDogadjaja.Zavrsen)
            {
                TempData["Greska"] = "Održan događaj se ne može otkazati.";
                return RedirectToAction("Detalji", new { id });
            }

            dogadjaj.Status = StatusDogadjaja.Otkazan;

            foreach (var kategorija in dogadjaj.Kategorije)
                foreach (var prijava in kategorija.Prijave)
                {
                    prijava.Status = StatusPrijave.Otkazana;
                    prijava.StartniBroj = null;
                }

            jedinicaPosla.SacuvajPromene();

            TempData["Uspeh"] = "Događaj je otkazan, a sve prijave su označene kao otkazane.";
            return RedirectToAction("Detalji", new { id });
        }
        //GET:/Dogadjaj/StartnaLista
        public IActionResult StartnaLista(int id)
        {

            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Include(d => d.Kategorije)
                .FirstOrDefault(d => d.DogadjajID == id);

            if (dogadjaj == null)
                return NotFound();

            var prijave = jedinicaPosla.PrijavaRepozitorijum
                .VratiZaDogadjaj(id)
                .Where(p => p.Status != StatusPrijave.Otkazana)
                .ToList();

            var model = new Models.Dogadjaj.StartnaListaViewModel
            {
                DogadjajID = dogadjaj.DogadjajID,
                NazivDogadjaja = dogadjaj.Naziv,
                DatumOdrzavanja = dogadjaj.DatumOdrzavanja,
                Lokacija = dogadjaj.Lokacija,
                BrojeviKonacni = dogadjaj.BrojeviKonacni,
                MozeUpravljati = vlasnistvo.MozeUpravljati(id, User),
                Ucesnici = prijave.Select((p, index) => new Models.Dogadjaj.UcesnikViewModel
                {
                    PrijavaID = p.PrijavaID,
                    DatumPrijave = p.DatumPrijave,
                    RedniBroj = index + 1,
                    ImePrezime = p.Trkac?.ImePrezime ?? "",
                    Pol = p.Trkac?.Pol ?? Pol.Muski,
                    Tim = p.Trkac?.Tim,
                    Grad = p.Trkac?.Grad,
                    Zemlja = p.Trkac?.Zemlja ?? "Srbija",
                    Kategorija = p.Kategorija?.Naziv ?? "",
                    JePlaceno = p.StatusPlacanja == StatusPlacanja.Placeno,
                    StartniBroj = p.StartniBroj
                }).ToList()
            };

            return View(model);
        }
        //GET:/Dogadjaj/Pretraga?upit=green
        [HttpGet]
        public IActionResult Pretraga(string upit)
        {
            if (string.IsNullOrWhiteSpace(upit) || upit.Trim().Length < 2)
                return Json(new List<object>());

            string u = upit.Trim().ToLower();
            DateTime danas = DateTime.Today;

            var rezultati = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Where(d => d.Status != StatusDogadjaja.Otkazan)   //otkazane trke se ne nude
                .Where(d => d.Naziv.ToLower().Contains(u) || d.Lokacija.ToLower().Contains(u))
                .OrderBy(d => d.DatumOdrzavanja < danas)           //prvo nadolazece, pa odrzane
                .ThenBy(d => d.DatumOdrzavanja)
                .Take(10)
                .Select(d => new
                {
                    id = d.DogadjajID,
                    naziv = d.Naziv,
                    lokacija = d.Lokacija,
                    datum = d.DatumOdrzavanja.ToString("dd.MM.yyyy"),
                    prosla = d.DatumOdrzavanja < danas
                })
                .ToList();

            return Json(rezultati);
        }
        // jeNov = true: pri kreiranju datumi ne smeju biti u proslosti.
        // Pri izmeni dozvoljavamo i stare dogadjaje (da se mogu ispraviti opis, slika...).
        private void ProveriDatume(KreirajDogadjajViewModel model, bool jeNov)
        {
            if (model.DatumOdrzavanja.Year < 2000 || model.RokPrijave.Year < 2000)
            {
                ModelState.AddModelError(string.Empty, "Unesite ispravne datume (godina mora biti 2000. ili kasnija).");
                return;
            }

            if (jeNov && model.DatumOdrzavanja.Date < DateTime.Today)
                ModelState.AddModelError(nameof(model.DatumOdrzavanja), "Datum održavanja ne može biti u prošlosti.");

            if (jeNov && model.RokPrijave.Date < DateTime.Today)
                ModelState.AddModelError(nameof(model.RokPrijave), "Rok prijave ne može biti u prošlosti.");

            if (model.RokPrijave.Date >= model.DatumOdrzavanja.Date)
                ModelState.AddModelError(nameof(model.RokPrijave),
                    "Rok prijave mora biti najkasnije dan pre održavanja trke.");
        }
        //vraca preusmeravanje ako organizator nema racun za uplatu, inace null
        private async Task<IActionResult?> ProveriRacunAsync()
        {
            var korisnik = await userManager.GetUserAsync(User);

            if (korisnik == null || !korisnik.ImaRacunZaUplatu)
            {
                TempData["Greska"] = "Pre kreiranja događaja administrator mora da podesi račun za uplatu kotizacija.";
                return RedirectToAction("PodesavanjaUplate", "Dashboard");
            }

            return null;
        }
    }
}
