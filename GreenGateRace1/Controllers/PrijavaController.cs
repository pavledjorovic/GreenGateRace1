using Domen;
using GreenGateRace1.Models.Prijava;
using GreenGateRace1.Servisi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Controllers
{
    [Authorize]
    public class PrijavaController : Controller
    {
        /*  private readonly IJedinicaPosla jedinicaPosla;
          private readonly UserManager<Korisnik> userManager;

          public PrijavaController(
              IJedinicaPosla jedinicaPosla,
              UserManager<Korisnik> userManager)
          {
              this.jedinicaPosla = jedinicaPosla;
              this.userManager = userManager;
          }*/

            private readonly IJedinicaPosla jedinicaPosla;
            private readonly UserManager<Korisnik> userManager;
            private readonly IEmailServis emailServis;
            private readonly QrKodServis qrKodServis;
            private readonly VlasnistvoServis vlasnistvo;
            private readonly StartniBrojServis startniBrojServis;
            private readonly PlatformaPodesavanja platforma;
            private readonly ILogger<PrijavaController> logger;

        public PrijavaController(
                 IJedinicaPosla jedinicaPosla,
                 UserManager<Korisnik> userManager,
                 IEmailServis emailServis,
                 QrKodServis qrKodServis,
                 VlasnistvoServis vlasnistvo,
                 StartniBrojServis startniBrojServis,
                 IOptions<PlatformaPodesavanja> platforma,
                 ILogger<PrijavaController> logger)
        {
            this.jedinicaPosla = jedinicaPosla;
            this.userManager = userManager;
            this.emailServis = emailServis;
            this.qrKodServis = qrKodServis;
            this.vlasnistvo = vlasnistvo;
            this.startniBrojServis = startniBrojServis;
            this.platforma = platforma.Value;
            this.logger = logger;
        }

            [HttpPost]
        public async Task<IActionResult> PrijaviAsync(int kategorijaId)
        {
            var kategorija = jedinicaPosla.KategorijaRepozitorijum
                 .VratiSve()
                 .Include(k => k.Dogadjaj)
                     .ThenInclude(d => d!.Organizator)
                 .Include(k => k.Prijave)
                 .Include(k => k.CenovniPeriodi)
                 .FirstOrDefault(k => k.KategorijaID == kategorijaId);

            if (kategorija == null)
                return NotFound();

            decimal iznos = kategorija.TrenutnaKotizacija;
            bool besplatno = iznos == 0;

            if (!besplatno && kategorija.Dogadjaj!.Organizator?.ImaRacunZaUplatu != true)
            {
                TempData["Greska"] = "Organizator još nije podesio uplatu za ovaj događaj.";
                return RedirectToAction("Detalji", "Dogadjaj",
                    new { id = kategorija.DogadjajID });
            }
            if (!kategorija.Dogadjaj!.PrijaveSuOtvorene)
            {
                TempData["Greska"] = "Prijave za ovaj događaj su zatvorene.";
                return RedirectToAction("Detalji", "Dogadjaj",
                    new { id = kategorija.DogadjajID });
            }
            if (!kategorija.ImaMesta)
            {
                TempData["Greska"] = "Mesta u ovoj kategoriji su popunjena.";
                return RedirectToAction("Detalji", "Dogadjaj",
                    new { id = kategorija.DogadjajID });
            }
           

            string trkacId = userManager.GetUserId(User)!;
            var organizator = kategorija.Dogadjaj!.Organizator;
           


            //provera da li je vec prijavljen
            if (jedinicaPosla.PrijavaRepozitorijum.VecPrijavljen(trkacId, kategorijaId))
            {
                TempData["Greska"] = "Već ste prijavljeni na ovu kategoriju!";
                return RedirectToAction("Detalji", "Dogadjaj",
                    new { id = kategorija.Dogadjaj!.DogadjajID });
            }

            var prijava = new Prijava
            {
                TrkacID = trkacId,
                KategorijaID = kategorijaId,
                DatumPrijave = DateTime.Now,
                IznosKotizacije = iznos,
                Status = StatusPrijave.Podneta,
                StatusPlacanja = StatusPlacanja.Nije,
                //primalac se zamrzava samo za placene prijave
                NazivPrimaoca = besplatno ? null : organizator!.NazivPrimaoca,
                RacunPrimaoca = besplatno ? null : organizator!.RacunPrimaoca
            };

            //besplatna prijava sa *slobodnim mestom* se odmah potvrdjuje
            if (besplatno)
            {
                prijava.Status = StatusPrijave.Potvrdjena;
                prijava.StatusPlacanja = StatusPlacanja.Placeno;
                prijava.DatumPlacanja = DateTime.Now;
                prijava.ReferenceTransakcije = "BESPLATNO";
                startniBrojServis.Dodeli(prijava);
            }

            jedinicaPosla.PrijavaRepozitorijum.Dodaj(prijava);
            try
            {
                jedinicaPosla.SacuvajPromene();
            }
            catch (DbUpdateException)
            {
                //baza je odbila upis(npr dupla prijava ili isti startni broj u isto vreme)
                TempData["Greska"] = "Prijava nije sačuvana. Ako ste već prijavljeni na ovu kategoriju, proverite svoj profil.";
                return RedirectToAction("Detalji", "Dogadjaj",
                    new { id = kategorija.DogadjajID });
            }

            //promenili smo potpis metode u async zbog ovoga
            //sta ako se ne posalje mejl
            // salji mejl potvrde
            // prijava je vec sacuvana, pa pad mejla ne sme da je ponisti
            string napomenaMejl = "";
            try
            {
                await PosaljiPotvrduPrijave(prijava.PrijavaID);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Slanje potvrde za prijavu {PrijavaID} nije uspelo.", prijava.PrijavaID);
                napomenaMejl = " Potvrdu na mejl trenutno nismo uspeli da pošaljemo.";
            }

            if (besplatno)
            {
                TempData["Uspeh"] = "Uspešno ste se prijavili! " +
                    "Trka je besplatna, vaša prijava je potvrđena." + napomenaMejl;
                return RedirectToAction("Index", "Profil");
            }

            TempData["Uspeh"] = "Uspešno ste se prijavili! Molimo vas da izvršite uplatu." + napomenaMejl;
            return RedirectToAction("Pregled", "Placanje", new { prijavaId = prijava.PrijavaID });
        }

        //Prijava Obrisi, samo neplacene prijave bez rezultata
        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Obrisi(int prijavaId)
        {
            var prijava = jedinicaPosla.PrijavaRepozitorijum
                .VratiSve()
                .Include(p => p.Kategorija)
                .Include(p => p.Rezultat)
                .FirstOrDefault(p => p.PrijavaID == prijavaId);

            if (prijava == null)
                return NotFound();

            int dogadjajId = prijava.Kategorija!.DogadjajID;
            if (!vlasnistvo.MozeUpravljati(dogadjajId, User))
                return Forbid();

            if (prijava.Rezultat != null)
            {
                TempData["Greska"] = "Prijava ima upisan rezultat i ne može se obrisati.";
                return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
            }

            //placena prijava je dokaz o uplati, ona se otkazuje, a ne brise
            if (prijava.StatusPlacanja == StatusPlacanja.Placeno)
            {
                TempData["Greska"] = "Plaćena prijava se ne briše. Otkažite je da ostane trag o uplati.";
                return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
            }

            jedinicaPosla.PrijavaRepozitorijum.Obrisi(prijava);
            jedinicaPosla.SacuvajPromene();

            TempData["Uspeh"] = "Prijava je obrisana.";
            return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
        }

        //Prijava Otkazi, prijava ostaje u bazi, a startni broj se oslobadja
        [HttpPost]
        [Authorize(Roles = "Organizator,Admin")]
        public IActionResult Otkazi(int prijavaId)
        {
            var prijava = jedinicaPosla.PrijavaRepozitorijum
                .VratiSve()
                .Include(p => p.Kategorija)
                .Include(p => p.Rezultat)
                .FirstOrDefault(p => p.PrijavaID == prijavaId);

            if (prijava == null)
                return NotFound();

            int dogadjajId = prijava.Kategorija!.DogadjajID;
            if (!vlasnistvo.MozeUpravljati(dogadjajId, User))
                return Forbid();

            if (prijava.Status == StatusPrijave.Otkazana)
            {
                TempData["Greska"] = "Prijava je već otkazana.";
                return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
            }

            if (prijava.Rezultat != null)
            {
                TempData["Greska"] = "Prijava ima upisan rezultat i ne može se otkazati.";
                return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
            }

            prijava.Status = StatusPrijave.Otkazana;
            prijava.StartniBroj = null;
            jedinicaPosla.SacuvajPromene();

            TempData["Uspeh"] = "Prijava je otkazana. Ako je uplata već primljena, povraćaj novca dogovorite direktno sa učesnikom.";
            return RedirectToAction("StartnaLista", "Dogadjaj", new { id = dogadjajId });
        }

        //pomocna metoda za slanje mejla
        private async Task PosaljiPotvrduPrijave(int prijavaId)
        {
            var prijava = jedinicaPosla.PrijavaRepozitorijum
                .VratiSve()
                .Include(p => p.Trkac)
                .Include(p => p.Kategorija)
                    .ThenInclude(k => k!.Dogadjaj)
                        .ThenInclude(d => d!.Organizator)
                .Include(p => p.Kategorija)
                    .ThenInclude(k => k!.CenovniPeriodi)
                .FirstOrDefault(p => p.PrijavaID == prijavaId);

            if (prijava?.Trkac?.Email == null) return;

            bool besplatno = prijava.IznosKotizacije == 0;
            var primalac = QrKodServis.VratiPrimaoca(prijava);
            if (!besplatno && primalac == null) return;

            byte[]? qrKod = null;
            string uplataRedovi = "";
            string uplataTekst;
            string iznosTekst = besplatno ? "Besplatno" : $"{prijava.IznosKotizacije:N2} RSD";

            if (besplatno)
            {
                uplataTekst = "<p><strong>Trka je besplatna</strong>, uplata nije potrebna. Vaša prijava je potvrđena.</p>";
            }
            else
            {
                qrKod = qrKodServis.GenerisiQrKod(prijava);

                uplataRedovi = $@"
            <tr><td style='padding: 8px; border-bottom: 1px solid #ddd;'><strong>Primalac:</strong></td>
                <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{System.Net.WebUtility.HtmlEncode(primalac!.NazivPrimaoca)}</td></tr>
            <tr><td style='padding: 8px; border-bottom: 1px solid #ddd;'><strong>Račun primaoca:</strong></td>
                <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{RacunPomocnik.Formatiraj(primalac.RacunPrimaoca)}</td></tr>
            <tr><td style='padding: 8px;'><strong>Poziv na broj:</strong></td>
                <td style='padding: 8px;'>00-{prijava.PrijavaID:D6}</td></tr>";

                //ako se cena menja do roka, navedi sve cene koje slede
                var cene = prijava.PreostaleCene();
                string ceneTekst = "";
                if (cene.Count > 1)
                {
                    string stavke = string.Join("", cene.Select(c =>
                        $"<li>{c.Od:dd.MM.yyyy} - {c.Do:dd.MM.yyyy}: <strong>{c.Cena:N2} RSD</strong></li>"));

                    ceneTekst = $@"
            <div style='background: #fff3cd; border: 1px solid #ffc107; padding: 15px; margin: 20px 0; border-radius: 5px;'>
                <p style='margin: 0;'><strong>Iznos i QR kod iz ovog mejla važe za uplate do {cene[0].Do:dd.MM.yyyy}.</strong> Cena zavisi od datuma uplate:</p>
                <ul>{stavke}</ul>
                <p style='margin: 0;'>Ako uplaćujete kasnije, novu uplatnicu ćete naći na svom profilu, u delu Moje prijave.</p>
            </div>";
                }

                uplataTekst = $@"
            <p><strong>Za uplatu kotizacije</strong> skenirajte QR kod iz priloga aplikacijom svoje banke (IPS Skeniraj), ili izvršite uplatu prema navedenim podacima.</p>
            {ceneTekst}
            <p><strong>Krajnji rok za uplatu je {prijava.Kategorija?.Dogadjaj?.RokPrijave:dd.MM.yyyy}.</strong></p>
            <p style='color: #6c757d; font-size: 14px;'>Vaša prijava biće potvrđena nakon što organizator evidentira uplatu. Startni brojevi se dodeljuju redom po vremenu uplate.</p>";
            }

            string htmlSadrzaj = $@"
        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
            <div style='background: #198754; color: white; padding: 20px; text-align: center;'>
                <h1 style='margin: 0;'>{platforma.Naziv}</h1>
            </div>
            <div style='padding: 20px; background: #f8f9fa;'>
                <h2>Potvrda prijave</h2>
                <p>Zdravo <strong>{prijava.Trkac.ImePrezime}</strong>,</p>
                <p>Uspešno ste se prijavili na trku! Evo detalja:</p>
                <table style='width: 100%; border-collapse: collapse; margin: 20px 0;'>
                    <tr><td style='padding: 8px; border-bottom: 1px solid #ddd;'><strong>Trka:</strong></td>
                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{prijava.Kategorija?.Dogadjaj?.Naziv}</td></tr>
                    <tr><td style='padding: 8px; border-bottom: 1px solid #ddd;'><strong>Kategorija:</strong></td>
                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{prijava.Kategorija?.Naziv}</td></tr>
                    <tr><td style='padding: 8px; border-bottom: 1px solid #ddd;'><strong>Datum:</strong></td>
                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{prijava.Kategorija?.Dogadjaj?.DatumOdrzavanja:dd.MM.yyyy}</td></tr>
                    <tr><td style='padding: 8px; border-bottom: 1px solid #ddd;'><strong>Lokacija:</strong></td>
                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{prijava.Kategorija?.Dogadjaj?.Lokacija}</td></tr>
                    <tr><td style='padding: 8px; border-bottom: 1px solid #ddd;'><strong>Iznos kotizacije:</strong></td>
                        <td style='padding: 8px; border-bottom: 1px solid #ddd;'>{iznosTekst}</td></tr>
                    {uplataRedovi}
                </table>
                {uplataTekst}
            </div>
            <div style='background: #212529; color: white; padding: 15px; text-align: center; font-size: 12px;'>
                © {DateTime.Now.Year} {platforma.Naziv}
            </div>
        </div>";

            await emailServis.PosaljiAsync(
                prijava.Trkac.Email,
                prijava.Trkac.ImePrezime,
                $"Potvrda prijave - {prijava.Kategorija?.Dogadjaj?.Naziv}",
                htmlSadrzaj,
                qrKod,
                qrKod != null ? "uplatnica-qr.png" : null);
        }
    }
}
