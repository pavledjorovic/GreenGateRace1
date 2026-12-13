using Domen;
using GreenGateRace1.Models.Kategorije;
using GreenGateRace1.Servisi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{
    public class KategorijaController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly VlasnistvoServis vlasnistvo;

        public KategorijaController(IJedinicaPosla jedinicaPosla, VlasnistvoServis vlasnistvo)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.vlasnistvo = vlasnistvo;
        }

        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Kreiraj(int dogadjajId)
        {
            if (!vlasnistvo.MozeUpravljati(dogadjajId, User))
                return Forbid();

            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum.Vrati(dogadjajId);
            if (dogadjaj == null) return NotFound();

            if (!dogadjaj.PrijaveSuOtvorene)
            {
                TempData["Greska"] = "Prijave su zatvorene ili je događaj otkazan, pa se kategorija ne može dodati.";
                return RedirectToAction("Detalji", "Dogadjaj", new { id = dogadjajId });
            }

            var model = new KreirajKategorijuViewModel
            {
                DogadjajID = dogadjajId
            };
            //predlog sledeceg startnog broja u sledecoj kategoriji
            var postojece = jedinicaPosla.KategorijaRepozitorijum
                .VratiSve()
                .Where(k => k.DogadjajID == dogadjajId && k.PocetniStartniBroj != null)
                .ToList();

            model.PocetniStartniBroj = postojece.Any()
                ? postojece.Max(k => k.PoslednjiStartniBroj!.Value) + 1
                : 1;

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Kreiraj(KreirajKategorijuViewModel model)
        {
            if (!vlasnistvo.MozeUpravljati(model.DogadjajID, User))
                return Forbid();

            var dogadjaj = jedinicaPosla.DogadjajRepozitorijum.Vrati(model.DogadjajID);
            if (dogadjaj == null) return NotFound();

            if (!dogadjaj.PrijaveSuOtvorene)
            {
                TempData["Greska"] = "Prijave su zatvorene ili je događaj otkazan, pa se kategorija ne može dodati.";
                return RedirectToAction("Detalji", "Dogadjaj", new { id = model.DogadjajID });
            }

            if (!ModelState.IsValid) return View(model);

            string? greskaOpsega = ProveriOpseg(
                model.DogadjajID, 0, model.PocetniStartniBroj!.Value, model.MaksUcesnika);

            if (greskaOpsega != null)
            {
                ModelState.AddModelError(nameof(model.PocetniStartniBroj), greskaOpsega);
                return View(model);
            }

            var kategorija = new Kategorija
            {
                Naziv = model.Naziv,
                Distanca = model.Distanca,
                Kotizacija = model.Kotizacija,
                MaksUcesnika = model.MaksUcesnika,
                Opis = model.Opis,
                DogadjajID = model.DogadjajID,
                PocetniStartniBroj = model.PocetniStartniBroj
            };

            jedinicaPosla.KategorijaRepozitorijum.Dodaj(kategorija);
            jedinicaPosla.SacuvajPromene();

            return RedirectToAction("Detalji", "Dogadjaj", new { id = model.DogadjajID });
        }

        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Izmeni(int id)
        {
            var kategorija = jedinicaPosla.KategorijaRepozitorijum.Vrati(id);

            if (kategorija == null)
                return NotFound();
            if (!vlasnistvo.MozeUpravljati(kategorija.DogadjajID, User))
                return Forbid();

            var model = new KreirajKategorijuViewModel
            {
                DogadjajID = kategorija.DogadjajID,
                Naziv = kategorija.Naziv,
                Distanca = kategorija.Distanca,
                Kotizacija = kategorija.Kotizacija,
                MaksUcesnika = kategorija.MaksUcesnika,
                Opis = kategorija.Opis,
                PocetniStartniBroj = kategorija.PocetniStartniBroj
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Izmeni(int id, KreirajKategorijuViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var kategorija = jedinicaPosla.KategorijaRepozitorijum
                .VratiSve()
                .Include(k => k.Prijave)
                .FirstOrDefault(k => k.KategorijaID == id);

            if (kategorija == null)
                return NotFound();
            if (!vlasnistvo.MozeUpravljati(kategorija.DogadjajID, User))
                return Forbid();

            if (model.MaksUcesnika < kategorija.BrojPrijavljenih)
            {
                ModelState.AddModelError(nameof(model.MaksUcesnika),
                    $"Već postoji {kategorija.BrojPrijavljenih} prijava, pa broj mesta ne može biti manji od toga.");
                return View(model);
            }

            int novoOd = model.PocetniStartniBroj!.Value;
            int novoDo = novoOd + model.MaksUcesnika - 1;

            if (kategorija.Prijave.Any(p => p.StartniBroj.HasValue &&
                                            (p.StartniBroj < novoOd || p.StartniBroj > novoDo)))
            {
                ModelState.AddModelError(nameof(model.PocetniStartniBroj),
                    "Već su dodeljeni brojevi van novog opsega. Opseg mora da obuhvati sve dodeljene brojeve.");
                return View(model);
            }

            string? greskaOpsega = ProveriOpseg(kategorija.DogadjajID, kategorija.KategorijaID, novoOd, model.MaksUcesnika);
            if (greskaOpsega != null)
            {
                ModelState.AddModelError(nameof(model.PocetniStartniBroj), greskaOpsega);
                return View(model);
            }

            kategorija.Naziv = model.Naziv;
            kategorija.Distanca = model.Distanca;
            kategorija.Kotizacija = model.Kotizacija;
            kategorija.MaksUcesnika = model.MaksUcesnika;
            kategorija.Opis = model.Opis;
            kategorija.PocetniStartniBroj = model.PocetniStartniBroj;

            jedinicaPosla.KategorijaRepozitorijum.Izmeni(kategorija);
            jedinicaPosla.SacuvajPromene();

            return RedirectToAction("Detalji", "Dogadjaj", new { id = kategorija.DogadjajID });
        }

        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Obrisi(int id)
        {
            var kategorija = jedinicaPosla.KategorijaRepozitorijum
                 .VratiSve()
                 .Include(k => k.Prijave)
                 .FirstOrDefault(k => k.KategorijaID == id);

            if (kategorija == null)
                return NotFound();

            if (!vlasnistvo.MozeUpravljati(kategorija.DogadjajID, User))
                return Forbid();

            int dogadjajId = kategorija.DogadjajID;

            bool jePoslednja = jedinicaPosla.KategorijaRepozitorijum
                .VratiSve()
                .Count(k => k.DogadjajID == dogadjajId) <= 1;

            if (jePoslednja)
            {
                TempData["Greska"] = "Događaj mora imati bar jednu kategoriju. Dodajte drugu pre brisanja ove.";
                return RedirectToAction("Detalji", "Dogadjaj", new { id = dogadjajId });
            }

            if (kategorija.Prijave.Any())
            {
                TempData["Greska"] = "Kategorija ima prijave i ne može da se obriše.";
                return RedirectToAction("Detalji", "Dogadjaj", new { id = dogadjajId });
            }

            jedinicaPosla.KategorijaRepozitorijum.Obrisi(kategorija);
            jedinicaPosla.SacuvajPromene();

            return RedirectToAction("Detalji", "Dogadjaj", new { id = dogadjajId });
        }

        //vraca poruku o gresci ako se opseg preklapa sa drugom kategorijom istog dogadjaja
        // izuzmiKategorijaId: 0 pri kreiranju, a pri izmeni ID kategorije koja se menja
        private string? ProveriOpseg(int dogadjajId, int izuzmiKategorijaId, int pocetni, int maks)
        {
            int kraj = pocetni + maks - 1;

            var druge = jedinicaPosla.KategorijaRepozitorijum
                .VratiSve()
                .Where(k => k.DogadjajID == dogadjajId
                         && k.KategorijaID != izuzmiKategorijaId
                         && k.PocetniStartniBroj != null)
                .ToList();

            foreach (var k in druge)
            {
                if (pocetni <= k.PoslednjiStartniBroj && kraj >= k.PocetniStartniBroj)
                    return $"Opseg {pocetni}–{kraj} se preklapa sa kategorijom \"{k.Naziv}\" " +
                           $"({k.PocetniStartniBroj}–{k.PoslednjiStartniBroj}).";
            }

            return null;
        }
    }
}


