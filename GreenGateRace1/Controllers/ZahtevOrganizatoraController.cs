using GreenGateRace1.Models.Zahtevi;
using GreenGateRace1.Servisi;
using Domen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{
    [Authorize]
    public class ZahtevOrganizatoraController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly UserManager<Korisnik> userManager;

        public ZahtevOrganizatoraController(IJedinicaPosla jedinicaPosla, UserManager<Korisnik> userManager)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.userManager = userManager;
        }

        //ZahtevOrganizatora/Posalji
        // GET: /ZahtevOrganizatora/Novi
        [HttpGet]
        public IActionResult Novi()
        {
            string korisnikId = userManager.GetUserId(User)!;

            if (User.IsInRole("Organizator") || User.IsInRole("Admin"))
            {
                TempData["Greska"] = "Već možete da organizujete događaje.";
                return RedirectToAction("Index", "Home");
            }

            if (jedinicaPosla.ZahtevOrganizatoraRepozitorijum.ImaAktivanZahtev(korisnikId))
            {
                TempData["Greska"] = "Već imate zahtev na čekanju.";
                return RedirectToAction("Index", "Home");
            }

            return View(new ZahtevOrganizatoraViewModel());
        }

        // POST: /ZahtevOrganizatora/Posalji
        [HttpPost]
        public IActionResult Posalji(ZahtevOrganizatoraViewModel model)
        {
            string korisnikId = userManager.GetUserId(User)!;

            if (User.IsInRole("Organizator") || User.IsInRole("Admin"))
            {
                TempData["Greska"] = "Već možete da organizujete događaje.";
                return RedirectToAction("Index", "Home");
            }
            if (jedinicaPosla.ZahtevOrganizatoraRepozitorijum.ImaAktivanZahtev(korisnikId))
            {
                TempData["Greska"] = "Već imate zahtev na čekanju.";
                return RedirectToAction("Index", "Home");
            }
            string racun = string.Empty;
            if (!string.IsNullOrWhiteSpace(model.RacunPrimaoca) &&
                !RacunPomocnik.TryNormalizuj(model.RacunPrimaoca, out racun, out string? greska))
            {
                ModelState.AddModelError(nameof(model.RacunPrimaoca), greska!);
            }
            if (!ModelState.IsValid)
                return View("Novi", model);

            var zahtev = new ZahtevOrganizatora
            {
                KorisnikID = korisnikId,
                DatumZahteva = DateTime.Now,
                Status = StatusZahteva.NaCekanju,
                NazivPrimaoca = model.NazivPrimaoca.Trim(),
                RacunPrimaoca = racun
            };

            jedinicaPosla.ZahtevOrganizatoraRepozitorijum.Dodaj(zahtev);
            jedinicaPosla.SacuvajPromene();

            TempData["Uspeh"] = "Zahtev za organizovanje događaja je poslat. Čeka se odobrenje administratora.";
            return RedirectToAction("Index", "Home");
        }

        // GET ZahtevOrganizatora/Pregled
        [Authorize(Roles = "Admin")]
        public IActionResult Pregled()
        {
            var zahtevi = jedinicaPosla.ZahtevOrganizatoraRepozitorijum.VratiNaCekanju().ToList();
            return View(zahtevi);
        }

        //ZahtevOrganizatora Odobri
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Odobri(int id)
        {
            var zahtev = jedinicaPosla.ZahtevOrganizatoraRepozitorijum.Vrati(id);
            if (zahtev == null) return NotFound();

            if (zahtev.Status != StatusZahteva.NaCekanju)
            {
                TempData["Greska"] = "Zahtev je već obrađen.";
                return RedirectToAction("Pregled");
            }

            var korisnik = await userManager.FindByIdAsync(zahtev.KorisnikID);
            if (korisnik == null)
            {
                TempData["Greska"] = "Korisnik iz zahteva više ne postoji.";
                return RedirectToAction("Pregled");
            }

            if (!await userManager.IsInRoleAsync(korisnik, "Organizator"))
            {
                var uloga = await userManager.AddToRoleAsync(korisnik, "Organizator");
                if (!uloga.Succeeded)
                {
                    TempData["Greska"] = "Dodela uloge organizatora nije uspela.";
                    return RedirectToAction("Pregled");
                }
            }

            // kopiram podatke za uplatu iz zahteva na korisnika
            if (!string.IsNullOrWhiteSpace(zahtev.RacunPrimaoca) &&
                !string.IsNullOrWhiteSpace(zahtev.NazivPrimaoca))
            {
                korisnik.NazivPrimaoca = zahtev.NazivPrimaoca;
                korisnik.RacunPrimaoca = zahtev.RacunPrimaoca;

                var upis = await userManager.UpdateAsync(korisnik);
                if (!upis.Succeeded)
                {
                    TempData["Greska"] = "Čuvanje podataka za uplatu nije uspelo.";
                    return RedirectToAction("Pregled");
                }
            }

            zahtev.Status = StatusZahteva.Odobren;
            zahtev.DatumOdgovora = DateTime.Now;
            jedinicaPosla.ZahtevOrganizatoraRepozitorijum.Izmeni(zahtev);
            jedinicaPosla.SacuvajPromene();

            TempData["Uspeh"] = "Zahtev je odobren.";
            return RedirectToAction("Pregled");
        }

        //ZahtevOrganizatora/Odbij
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Odbij(int id)
        {
            var zahtev = jedinicaPosla.ZahtevOrganizatoraRepozitorijum.Vrati(id);
            if (zahtev == null) return NotFound();

            if (zahtev.Status != StatusZahteva.NaCekanju)
            {
                TempData["Greska"] = "Zahtev je već obrađen.";
                return RedirectToAction("Pregled");
            }

            zahtev.Status = StatusZahteva.Odbijen;
            zahtev.DatumOdgovora = DateTime.Now;
            jedinicaPosla.ZahtevOrganizatoraRepozitorijum.Izmeni(zahtev);
            jedinicaPosla.SacuvajPromene();

            TempData["Uspeh"] = "Zahtev je odbijen.";
            return RedirectToAction("Pregled");
        }
    }
}
