using Domen;
using GreenGateRace1.Models;
using GreenGateRace1.Models.Home;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PristupPodacima.JedinicaPosla;
using System.Diagnostics;
using System.Security.Claims;

namespace GreenGateRace1.Controllers
{
    public class HomeController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;

        public HomeController(IJedinicaPosla jedinicaPosla)
        {
            this.jedinicaPosla = jedinicaPosla;
        }

        public IActionResult Index()
        {
            var danas = DateTime.Now.Date;

            var nadolazece = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Include(d => d.Kategorije)
                .Where(d => d.DatumOdrzavanja >= danas && d.Status != StatusDogadjaja.Otkazan)
                .OrderBy(d => d.DatumOdrzavanja)
                .Take(6)
                .ToList();

            var prethodnaNedelja = jedinicaPosla.DogadjajRepozitorijum
                .VratiSve()
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.Prijave)
                        .ThenInclude(p => p.Rezultat)
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.Prijave)
                        .ThenInclude(p => p.Trkac)
                .Where(d => d.DatumOdrzavanja >= danas.AddDays(-7) && d.DatumOdrzavanja < danas)
                .OrderByDescending(d => d.DatumOdrzavanja)
                .ToList();

            var proslaNedeljaViewModel = prethodnaNedelja.Select(d => new ProsleTrkeViewModel
            {
                DogadjajID = d.DogadjajID,
                Naziv = d.Naziv,
                Datum = d.DatumOdrzavanja,
                Lokacija = d.Lokacija,
                Pobednici = d.Kategorije.Select(k =>
                {
                    var pobednik = k.Prijave
                        .Where(p => p.Rezultat != null && p.Rezultat.Zavrsio && p.Rezultat.Plasman == 1)
                        .Select(p => new { p.Trkac, p.Rezultat })
                        .FirstOrDefault();

                    return new PobednikKategorije
                    {
                        NazivKategorije = k.Naziv,
                        ImePobednika = pobednik?.Trkac?.ImePrezime,
                        Vreme = pobednik?.Rezultat?.VremeFormatiran
                    };
                }).Where(p => p.ImePobednika != null).ToList()
            }).Where(pt => pt.Pobednici.Any()).ToList();

            var model = new PocetnaViewModel
            {
                NadolazeceTrke = nadolazece,
                ProsleTrke = proslaNedeljaViewModel
            };

            var korisnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            model.ImaAktivanZahtev = korisnikId != null
                && jedinicaPosla.ZahtevOrganizatoraRepozitorijum.ImaAktivanZahtev(korisnikId);

            return View(model);
        }
    }
}
