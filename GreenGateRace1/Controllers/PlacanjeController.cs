using Domen;
using GreenGateRace1.Models.Placanje;
using GreenGateRace1.Servisi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PristupPodacima.JedinicaPosla;
using QRCoder;

namespace GreenGateRace1.Controllers
{
    [Authorize]
    //, proveri
    public class PlacanjeController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly UserManager<Korisnik> userManager;
        private readonly QrKodServis qrKodServis;
        private readonly VlasnistvoServis vlasnistvo;
        private readonly StartniBrojServis startniBrojServis;

        //test podaci primaoca  kasnije ce svaki organizator imati svoj racun
        //private const string RacunPrimaoca = "160000000000000016" , 18 cifara bez crtica
        //private const string NazivPrimaoca = "Udruzenje za razvoj sportskog turizma Zelena vrata Kopaonika";

        public PlacanjeController(
           IJedinicaPosla jedinicaPosla,
           UserManager<Korisnik> userManager,
           QrKodServis qrKodServis,
           VlasnistvoServis vlasnistvo,
           StartniBrojServis startniBrojServis)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.userManager = userManager;
            this.qrKodServis = qrKodServis;
            this.vlasnistvo = vlasnistvo;
            this.startniBrojServis = startniBrojServis;
        }

        // GET: /Placanje/Pregled
        public IActionResult Pregled(int prijavaId)
        {
            var prijava = VratiPrijavu(prijavaId);
            if (prijava == null) return NotFound();

            // Samo vlasnik prijave sme da vidi svoju uplatnicu
            if (prijava.TrkacID != userManager.GetUserId(User))
                return Forbid();

            if (prijava.Status == StatusPrijave.Otkazana)
            {
                TempData["Greska"] = "Ova prijava je otkazana.";
                return RedirectToAction("Index", "Profil");
            }

            //neplacena prijava se placa po ceni koja vazi danas
            decimal iznos = prijava.IznosNaDan(DateTime.Today);
            if (iznos == 0)
            {
                TempData["Uspeh"] = "Ova prijava je besplatna, uplata nije potrebna.";
                return RedirectToAction("Index", "Profil");
            }

            var primalac = QrKodServis.VratiPrimaoca(prijava);
            if (primalac == null)
            {
                TempData["Greska"] = "Organizator još nije uneo podatke za uplatu.";
                return RedirectToAction("Index", "Profil");
            }

            var model = new PlacanjeViewModel
            {
                PrijavaID = prijava.PrijavaID,
                NazivDogadjaja = prijava.Kategorija?.Dogadjaj?.Naziv ?? "",
                NazivKategorije = prijava.Kategorija?.Naziv ?? "",
                RokPrijave = prijava.Kategorija?.Dogadjaj?.RokPrijave ?? DateTime.MinValue,
                ImePrezimeTrkaca = prijava.Trkac?.ImePrezime ?? "",
                Iznos = iznos,
                Cene = prijava.PreostaleCene(),
                StatusPlacanja = prijava.StatusPlacanja,
                RacunPrimaoca = RacunPomocnik.Formatiraj(primalac.RacunPrimaoca),
                NazivPrimaoca = primalac.NazivPrimaoca!,
                PozivNaBroj = prijava.PrijavaID.ToString("D6"),
                SvrhaUplate = $"Kotizacija - {prijava.Kategorija?.Dogadjaj?.Naziv}"
            };

            return View(model);
        }

        //GET vraca PNG sliku QR koda
        //bez kesiranja: iznos u kodu se menja kad pocne novi cenovni period
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult QrKod(int prijavaId)
        {
            var prijava = VratiPrijavu(prijavaId);
            if (prijava == null) return NotFound();

            if (prijava.TrkacID != userManager.GetUserId(User))
                return Forbid();

            if (prijava.Status == StatusPrijave.Otkazana)
                return NotFound();

            if (prijava.IznosNaDan(DateTime.Today) == 0)
                return NotFound();

            if (QrKodServis.VratiPrimaoca(prijava) == null)
                return NotFound();

            byte[] qrBytes = qrKodServis.GenerisiQrKod(prijava);
            return File(qrBytes, "image/png");
        }

        // POST: /Placanje/PotvrdiUplatu - organizator potvrdjuje uplatu
        // datumUplate je dan kada je trkac uplatio (sa izvoda), po njemu se odredjuje cena
        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult PotvrdiUplatu(int prijavaId, DateTime? datumUplate)
        {
            var prijava = VratiPrijavu(prijavaId);
            if (prijava == null) return NotFound();

            int dogadjajId = prijava.Kategorija!.DogadjajID;

            if (!vlasnistvo.MozeUpravljati(dogadjajId, User))
                return Forbid();

            if (prijava.Status == StatusPrijave.Otkazana)
            {
                TempData["Greska"] = "Otkazana prijava ne može da se potvrdi.";
                return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
            }

            var dogadjaj = prijava.Kategorija!.Dogadjaj!;

            if (dogadjaj.Status == StatusDogadjaja.Otkazan)
            {
                TempData["Greska"] = "Događaj je otkazan, uplata se ne može potvrditi.";
                return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
            }

            //uplata se moze potvrditi najkasnije na dan trke
            if (dogadjaj.DatumOdrzavanja.Date < DateTime.Today)
            {
                TempData["Greska"] = "Trka je već održana, uplata se više ne može potvrditi.";
                return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
            }

            //dupli klik ili ponovna potvrda ne sme da pomeri datum placanja,
            //jer po njemu se odredjuje redosled startnih brojeva
            if (prijava.StatusPlacanja == StatusPlacanja.Placeno)
            {
                TempData["Uspeh"] = "Uplata je već potvrđena.";
                return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
            }

            if (!ModelState.IsValid || datumUplate == null ||
                datumUplate.Value.Date > DateTime.Today ||
                datumUplate.Value.Date < prijava.DatumPrijave.Date)
            {
                TempData["Greska"] = $"Datum uplate mora biti između datuma prijave ({prijava.DatumPrijave:dd.MM.yyyy}) i današnjeg dana.";
                return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
            }

            //iznos se racuna pre promene statusa, jer se placenoj prijavi vise ne menja
            DateTime danUplate = datumUplate.Value.Date;
            prijava.IznosKotizacije = prijava.IznosNaDan(danUplate);

            prijava.StatusPlacanja = StatusPlacanja.Placeno;
            prijava.Status = StatusPrijave.Potvrdjena;
            //za danasnju uplatu pamti se i vreme, zbog redosleda startnih brojeva
            prijava.DatumPlacanja = danUplate == DateTime.Today ? DateTime.Now : danUplate;
            prijava.ReferenceTransakcije = $"MAN-{DateTime.Now:yyyyMMddHHmmss}-{prijavaId}";

            bool dobioBroj = startniBrojServis.Dodeli(prijava);

            jedinicaPosla.PrijavaRepozitorijum.Izmeni(prijava);
            jedinicaPosla.SacuvajPromene();

            string potvrda = $"Uplata od {prijava.IznosKotizacije:N2} RSD ({danUplate:dd.MM.yyyy}) je potvrđena";
            TempData["Uspeh"] = dobioBroj
             ? $"{potvrda}."
             : $"{potvrda}, ali startni broj nije dodeljen. Proverite opseg brojeva u izmeni kategorije.";
            return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
        }

        //pomocne metode

        private Prijava? VratiPrijavu(int prijavaId) =>
            jedinicaPosla.PrijavaRepozitorijum
                .VratiSve()
                .Include(p => p.Trkac)
                .Include(p => p.Kategorija)
                    .ThenInclude(k => k!.Dogadjaj)
                         .ThenInclude(d => d!.Organizator)
                .Include(p => p.Kategorija)
                    .ThenInclude(k => k!.CenovniPeriodi)
                .FirstOrDefault(p => p.PrijavaID == prijavaId);


    }
}
