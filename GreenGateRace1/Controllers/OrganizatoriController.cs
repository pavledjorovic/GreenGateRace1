using Domen;
using GreenGateRace1.Models.Organizatori;
using GreenGateRace1.Servisi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GreenGateRace1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrganizatoriController : Controller
    {
        private readonly UserManager<Korisnik> userManager;

        public OrganizatoriController(UserManager<Korisnik> userManager)
        {
            this.userManager = userManager;
        }

        // GET:Organizatori
        public async Task<IActionResult> Index()
        {
            var organizatori = await userManager.GetUsersInRoleAsync("Organizator");
            var admini = await userManager.GetUsersInRoleAsync("Admin");

            //admin takodje pravi dogadjaje, pa ima isti racun za uplatu
            var lista = organizatori
                .Concat(admini)
                .DistinctBy(k => k.Id)
                .OrderBy(k => k.Prezime)
                .ThenBy(k => k.Ime)
                .ToList();

            return View(lista);
        }

        //GET:/Organizatori/Racun
        [HttpGet]
        public async Task<IActionResult> Racun(string id)
        {
            var korisnik = await userManager.FindByIdAsync(id);
            if (korisnik == null || !await MozeDaOrganizuje(korisnik))
                return NotFound();

            var model = new RacunOrganizatoraViewModel
            {
                KorisnikID = korisnik.Id,
                ImePrezime = korisnik.ImePrezime,
                NazivPrimaoca = korisnik.NazivPrimaoca ?? "",
                RacunPrimaoca = korisnik.RacunPrimaoca ?? ""
            };
            return View(model);
        }

        //POST:Organizatori/Racun
        [HttpPost]
        public async Task<IActionResult> Racun(RacunOrganizatoraViewModel model)
        {
            var korisnik = await userManager.FindByIdAsync(model.KorisnikID);
            if (korisnik == null || !await MozeDaOrganizuje(korisnik))
                return NotFound();

            string racun = string.Empty;
            if (!string.IsNullOrWhiteSpace(model.RacunPrimaoca) &&
                !RacunPomocnik.TryNormalizuj(model.RacunPrimaoca, out racun, out string? greska))
            {
                ModelState.AddModelError(nameof(model.RacunPrimaoca), greska!);
            }

            if (!ModelState.IsValid)
            {
                model.ImePrezime = korisnik.ImePrezime;
                return View(model);
            }

            korisnik.NazivPrimaoca = model.NazivPrimaoca.Trim();
            korisnik.RacunPrimaoca = racun;

            var rezultat = await userManager.UpdateAsync(korisnik);
            if (!rezultat.Succeeded)
            {
                TempData["Greska"] = "Čuvanje nije uspelo. Pokušajte ponovo.";
                model.ImePrezime = korisnik.ImePrezime;
                return View(model);
            }

            TempData["Uspeh"] = $"Podaci za uplatu su sačuvani ({korisnik.ImePrezime}).";
            return RedirectToAction("Index");
        }

        //racun se dodeljuje samo onima koji mogu da prave dogadjaje
        private async Task<bool> MozeDaOrganizuje(Korisnik korisnik) =>
            await userManager.IsInRoleAsync(korisnik, "Organizator") ||
            await userManager.IsInRoleAsync(korisnik, "Admin");
    }
}
