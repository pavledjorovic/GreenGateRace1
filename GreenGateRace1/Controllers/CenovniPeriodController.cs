using GreenGateRace1.Servisi;
using Domen;
using GreenGateRace1.Models.CenovniPeriodi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{

    [Authorize(Roles = "Organizator,Admin")]
    public class CenovniPeriodController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly VlasnistvoServis vlasnistvo;

        public CenovniPeriodController(IJedinicaPosla jedinicaPosla, VlasnistvoServis vlasnistvo)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.vlasnistvo = vlasnistvo;
        }

        // GET: /CenovniPeriod/Upravljaj?kategorijaId=5
        public IActionResult Upravljaj(int kategorijaId)
        {
            var kategorija = jedinicaPosla.KategorijaRepozitorijum
                .VratiSve()
                .Include(k => k.Dogadjaj)
                .Include(k => k.CenovniPeriodi)
                .FirstOrDefault(k => k.KategorijaID == kategorijaId);

            if (kategorija == null)
                return NotFound();
            if (!vlasnistvo.MozeUpravljati(kategorija.DogadjajID, User))
                return Forbid();

            var model = new UpravljajPeriodimaViewModel
            {
                KategorijaID = kategorija.KategorijaID,
                DogadjajID = kategorija.DogadjajID,
                NazivKategorije = kategorija.Naziv,
                NazivDogadjaja = kategorija.Dogadjaj?.Naziv ?? "",
                OsnovnaKotizacija = kategorija.Kotizacija,
                Periodi = kategorija.CenovniPeriodi
                        .OrderBy(cp => cp.DatumOd)
                        .ToList()
            };

            return View(model);
        }

        // POST: /CenovniPeriod/Dodaj
        [HttpPost]
        public IActionResult Dodaj(int kategorijaId, DateTime datumOd, DateTime datumDo, decimal cena)
        {
            var kategorija = jedinicaPosla.KategorijaRepozitorijum
                .VratiSve()
                .Include(k => k.CenovniPeriodi)
                .FirstOrDefault(k => k.KategorijaID == kategorijaId);

            if (kategorija == null)
                return NotFound();
            if (!vlasnistvo.MozeUpravljati(kategorija.DogadjajID, User))
                return Forbid();

            if (cena < 0 || cena > 100000)
            {
                TempData["Greska"] = "Cena mora biti između 0 i 100000 din (0 znači besplatno).";
                return RedirectToAction("Upravljaj", new { kategorijaId });
            }

            // Validacija: datum od mora biti pre datuma do
            if (datumOd >= datumDo)
            {
                TempData["Greska"] = "Datum početka mora biti pre datuma kraja.";
                return RedirectToAction("Upravljaj", new { kategorijaId });
            }

            // Validacija: preklapanje sa postojećim periodima
            bool preklapanje = kategorija.CenovniPeriodi.Any(cp =>
                datumOd <= cp.DatumDo && datumDo >= cp.DatumOd);

            if (preklapanje)
            {
                TempData["Greska"] = "Period se preklapa sa postojećim periodom!";
                return RedirectToAction("Upravljaj", new { kategorijaId });
            }

            var period = new CenovniPeriod
            {
                KategorijaID = kategorijaId,
                DatumOd = datumOd,
                DatumDo = datumDo,
                Cena = cena
            };

            jedinicaPosla.CenovniPeriodRepozitorijum.Dodaj(period);
            jedinicaPosla.SacuvajPromene();

            TempData["Uspeh"] = "Cenovni period je dodat.";
            return RedirectToAction("Upravljaj", new { kategorijaId });
        }

        // POST: /CenovniPeriod/Obrisi
        [HttpPost]
        public IActionResult Obrisi(int id)
        {
            var period = jedinicaPosla.CenovniPeriodRepozitorijum.Vrati(id);

            if (period == null)
                return NotFound();

            var kategorija = jedinicaPosla.KategorijaRepozitorijum.Vrati(period.KategorijaID);
            if (kategorija == null)
                return NotFound();

            if (!vlasnistvo.MozeUpravljati(kategorija.DogadjajID, User))
                return Forbid();

            int kategorijaId = period.KategorijaID;

            jedinicaPosla.CenovniPeriodRepozitorijum.Obrisi(period);
            jedinicaPosla.SacuvajPromene();

            TempData["Uspeh"] = "Cenovni period je obrisan.";
            return RedirectToAction("Upravljaj", new { kategorijaId });
        }
    }

}
