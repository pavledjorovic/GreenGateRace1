using Domen;
using GreenGateRace1.Models.Nalog;
using GreenGateRace1.Servisi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{
    public class NalogController : Controller
    {
        private readonly UserManager<Korisnik> userManager;
        private readonly SignInManager<Korisnik> signInManager;
        private readonly IJedinicaPosla jedinicaPosla;
        private readonly FajlServis fajlServis;

        public NalogController(
            UserManager<Korisnik> userManager,
            SignInManager<Korisnik> signInManager,
            IJedinicaPosla jedinicaPosla,
             FajlServis fajlServis)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.jedinicaPosla = jedinicaPosla;
            this.fajlServis = fajlServis;
        }

        // GET: /Nalog/Registracija
        public IActionResult Registracija() => View();

        //Post /Nalog/Registracija
        [HttpPost]
        public async Task<IActionResult> Registracija(RegistracijaViewModel model)
        {
            string racunZahteva = string.Empty;
            if (model.ZeliOrganizator)
            {
                if (string.IsNullOrWhiteSpace(model.NazivPrimaoca))
                    ModelState.AddModelError(nameof(model.NazivPrimaoca), "Unesite naziv primaoca uplate.");

                if (!RacunPomocnik.TryNormalizuj(model.RacunPrimaoca, out racunZahteva, out string? greskaRacuna))
                    ModelState.AddModelError(nameof(model.RacunPrimaoca), greskaRacuna!);
            }

            var greskaSlike = fajlServis.Proveri(model.SlikaFajl);
            if (greskaSlike != null)
                ModelState.AddModelError(nameof(model.SlikaFajl), greskaSlike);

            if (model.DatumRodjenja.Date > DateTime.Today || model.DatumRodjenja.Year < 1900)
                ModelState.AddModelError(nameof(model.DatumRodjenja), "Unesite ispravan datum rođenja.");

            if (!ModelState.IsValid) return View(model);
            //pogledaj 
            string? putanjaSlike = null;
            if (model.SlikaFajl != null)
                putanjaSlike = await fajlServis.SacuvajSlikuAsync(model.SlikaFajl, "korisnici");

            var korisnik = new Korisnik
            {
                UserName = model.Email,
                Email = model.Email,
                Ime = model.Ime,
                Prezime = model.Prezime,
                DatumRodjenja = model.DatumRodjenja,
                Grad = model.Grad,
                Tim = model.Tim,
                Pol = model.Pol,
                Zemlja = model.Zemlja,
                Slika = putanjaSlike
            };

            var rezultat = await userManager.CreateAsync(korisnik, model.Lozinka);
            if (rezultat.Succeeded)
            {
                await userManager.AddClaimAsync(korisnik,                   //Da bi mi prikazalo Zdravo,Pavle ili samo 
                     new System.Security.Claims.Claim("Ime", korisnik.Ime)); //ime kad se registrujem i prijavim
                await userManager.AddToRoleAsync(korisnik, "Trkac");

                if (model.ZeliOrganizator)
                {
                    jedinicaPosla.ZahtevOrganizatoraRepozitorijum.Dodaj(new ZahtevOrganizatora
                    {
                        KorisnikID = korisnik.Id,
                        DatumZahteva = DateTime.Now,
                        Status = StatusZahteva.NaCekanju,
                        NazivPrimaoca = model.NazivPrimaoca!.Trim(),
                        RacunPrimaoca = racunZahteva
                    });
                    jedinicaPosla.SacuvajPromene();

                    TempData["Uspeh"] = "Uspešno ste se registrovali! Vaš zahtev za organizovanje događaja je poslat administratoru na odobrenje.";
                }
                else
                {
                    TempData["Uspeh"] = "Uspešno ste se registrovali!";
                }

                await signInManager.SignInAsync(korisnik, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var greska in rezultat.Errors)
                ModelState.AddModelError(string.Empty, greska.Description);
            fajlServis.ObrisiSliku(putanjaSlike);   //registracija nije uspela, slika ne ostaje na disku

            return View(model);
        }
        // GET: /Nalog/Prijava
        public IActionResult Prijava(string? returnUrl = null)
        {
            return View(new PrijavaViewModel { ReturnUrl = returnUrl });
        }

        // POST: /Nalog/Prijava
        [HttpPost]
        public async Task<IActionResult> Prijava(PrijavaViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var rezultat = await signInManager.PasswordSignInAsync(
                model.Email, model.Lozinka, model.ZapamtiMe, lockoutOnFailure: true);

            if (rezultat.Succeeded)
            {
                //vracamo korisnika gde je krenuo, ali samo na adresu unutar naseg sajta
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return LocalRedirect(model.ReturnUrl);

                return RedirectToAction("Index", "Home");
            }

            if (rezultat.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty,
                    "Nalog je privremeno zaključan zbog previše neuspešnih pokušaja. Pokušajte ponovo za nekoliko minuta.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Pogrešan email ili lozinka.");
            return View(model);
        }
        // POST: /Nalog/Odjava
        [HttpPost]
        public async Task<IActionResult> Odjava()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        //GET:/Nalog/PromeniLozinku
        [Authorize]
        [HttpGet]
        public IActionResult PromeniLozinku() => View();

        //POST:/Nalog/PromeniLozinku
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> PromeniLozinku(PromenaLozinkeViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var korisnik = await userManager.GetUserAsync(User);
            if (korisnik == null) return Challenge();

            var rezultat = await userManager.ChangePasswordAsync(
                korisnik, model.TrenutnaLozinka, model.NovaLozinka);

            if (!rezultat.Succeeded)
            {
                foreach (var greska in rezultat.Errors)
                    ModelState.AddModelError(string.Empty, greska.Description);
                return View(model);
            }
            // promena lozinke menja "security stamp"; osvezavamo prijavu da korisnik ostane ulogovan,
            // a sve ostale sesije (drugi uredjaji) se tako odjavljuju
            await signInManager.RefreshSignInAsync(korisnik);

            TempData["Uspeh"] = "Lozinka je promenjena.";
            return RedirectToAction("Index", "Profil");
        }
        // GET: /Nalog/Zabranjen
        public IActionResult Zabranjen() => View();
    }
}
