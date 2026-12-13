
using Domen;
using GreenGateRace1.Models.Dashboard;
using GreenGateRace1.Servisi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{
    [Authorize(Roles = "Organizator,Admin")]
    public class DashboardController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly UserManager<Korisnik> userManager;

        public DashboardController(
            IJedinicaPosla jedinicaPosla,
            UserManager<Korisnik> userManager)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.userManager = userManager;
        }

        public IActionResult Index()
        {
            string organizatorId = userManager.GetUserId(User)!;
            bool jeAdmin = User.IsInRole("Admin");

            var upit = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.Prijave)
                .AsQueryable();

            // Admin vidi sve dogadjaje, organizator samo svoje
            var dogadjaji = (jeAdmin
                    ? upit
                    : upit.Where(d => d.OrganizatorID == organizatorId))
                .OrderByDescending(d => d.DatumOdrzavanja)
                .ToList();

            var model = new DashboardViewModel
            {
                Redovi = dogadjaji.Select(d =>
                {
                    var svePrijave = d.Kategorije.SelectMany(k => k.Prijave)
                        .Where(p => p.Status != StatusPrijave.Otkazana)
                        .ToList();

                    return new DashboardRed
                    {
                        DogadjajID = d.DogadjajID,
                        Naziv = d.Naziv,
                        DatumOdrzavanja = d.DatumOdrzavanja,
                        Status = d.Status,
                        BrojKategorija = d.Kategorije.Count,
                        BrojPrijavljenih = svePrijave.Count,
                        BrojPlacenih = svePrijave.Count(p => p.StatusPlacanja == StatusPlacanja.Placeno),
                        Prihod = svePrijave
                            .Where(p => p.StatusPlacanja == StatusPlacanja.Placeno)
                            .Sum(p => p.IznosKotizacije),
                        BrojeviKonacni = d.BrojeviKonacni
                    };
                }).ToList()
            };

            return View(model);
        }
        // GET: samo prikaz,izmenu radi administrator
        [HttpGet]
        public async Task<IActionResult> PodesavanjaUplate()
        {
            var korisnik = await userManager.GetUserAsync(User);
            if (korisnik == null) return Challenge();

            return View(korisnik);
        }

    }
}
