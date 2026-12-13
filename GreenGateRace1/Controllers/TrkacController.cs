using Domen;
using GreenGateRace1.Models.Trkac;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{
    public class TrkacController : Controller
    {
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly UserManager<Korisnik> userManager;

        public TrkacController(IJedinicaPosla jedinicaPosla, UserManager<Korisnik> userManager)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.userManager = userManager;
        }

        // GET: /Trkac/Pretraga?upit=pav
        [HttpGet]
        public IActionResult Pretraga(string upit)
        {
            if (string.IsNullOrWhiteSpace(upit) || upit.Trim().Length < 2)
                return Json(new List<object>());

            string u = upit.Trim().ToLower();

            var rezultati = userManager.Users
                .Where(k =>
                    (k.Ime + " " + k.Prezime).ToLower().Contains(u) ||
                    (k.Tim != null && k.Tim.ToLower().Contains(u)))
                .Take(10)
                .Select(k => new
                {
                    id = k.Id,
                    imePrezime = k.Ime + " " + k.Prezime,
                    tim = k.Tim,
                    grad = k.Grad
                })
                .ToList();

            return Json(rezultati);
        }

        // GET: /Trkac/Profil/{id}
        public IActionResult Profil(string id)
        {
            var trkac = userManager.Users.FirstOrDefault(k => k.Id == id);
            if (trkac == null)
                return NotFound();

            var prijave = jedinicaPosla.PrijavaRepozitorijum
                .VratiZaTrkaca(trkac.Id)
                .Where(p => p.Status != StatusPrijave.Otkazana)
                .ToList();

            int zavrsenihTrka = prijave.Count(p => p.Rezultat != null && p.Rezultat.Zavrsio);

            var model = new JavniProfilViewModel
            {
                Ime = trkac.Ime,
                Prezime = trkac.Prezime,
                Grad = trkac.Grad,
                Tim = trkac.Tim,
                Slika = trkac.Slika,
                Rang = Models.Profil.Rang.OdrediRang(zavrsenihTrka),
                Istorija = prijave
                    .Where(p => p.Rezultat != null && p.Rezultat.Zavrsio)
                    .Select(p => new JavnaTrka
                    {
                        NazivDogadjaja = p.Kategorija?.Dogadjaj?.Naziv ?? "",
                        DogadjajID = p.Kategorija?.DogadjajID ?? 0,
                        NazivKategorije = p.Kategorija?.Naziv ?? "",
                        DatumTrke = p.Kategorija?.Dogadjaj?.DatumOdrzavanja ?? DateTime.MinValue,
                        VremeFormatiran = p.Rezultat?.VremeFormatiran,
                        Plasman = p.Rezultat?.Plasman
                    })
                    .OrderByDescending(x => x.DatumTrke)
                    .ToList()
            };

            return View(model);
        }
    }
}
