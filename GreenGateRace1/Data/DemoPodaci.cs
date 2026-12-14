using Domen;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PristupPodacima;
using System.Security.Claims;

namespace GreenGateRace1.Data
{
    //demo podaci za pregled aplikacije: organizator, trkaci, dogadjaji, prijave i rezultati
    //pokrece se samo u Development okruzenju i samo ako u bazi jos nema nijednog dogadjaja,
    //pa nikada ne dira bazu koja vec ima prave podatke
    public static class DemoPodaci
    {
        public const string DemoLozinka = "Demo123";

        public static async Task InicijalizujAsync(
            UserManager<Korisnik> userManager,
            AppDbContext context,
            ILogger logger)
        {
            if (await context.Dogadjaji.AnyAsync())
                return;

            DateTime danas = DateTime.Today;

            //korisnici
            var organizator = await NapraviKorisnika(userManager, "organizator@demo.rs",
                "Marko", "Petrović", Pol.Muski, new DateTime(1985, 3, 12), "Kraljevo", "Green Gate Running");
            if (organizator == null)
            {
                logger.LogWarning("Demo podaci nisu ubaceni: kreiranje demo organizatora nije uspelo.");
                return;
            }
            await userManager.AddToRoleAsync(organizator, "Organizator");
            organizator.NazivPrimaoca = "Green Gate Running";
            organizator.RacunPrimaoca = "160000000000000016";
            await userManager.UpdateAsync(organizator);

            var ana = await NapraviKorisnika(userManager, "ana@demo.rs",
                "Ana", "Jovanović", Pol.Zenski, new DateTime(1995, 7, 4), "Beograd", "BG Runners");
            var nikola = await NapraviKorisnika(userManager, "nikola@demo.rs",
                "Nikola", "Ilić", Pol.Muski, new DateTime(1990, 11, 20), "Beograd", null);
            var jelena = await NapraviKorisnika(userManager, "jelena@demo.rs",
                "Jelena", "Marković", Pol.Zenski, new DateTime(1998, 2, 15), "Kraljevo", "Green Gate Running");
            var stefan = await NapraviKorisnika(userManager, "stefan@demo.rs",
                "Stefan", "Nikolić", Pol.Muski, new DateTime(1993, 9, 1), "Niš", null);
            var milica = await NapraviKorisnika(userManager, "milica@demo.rs",
                "Milica", "Stojanović", Pol.Zenski, new DateTime(2000, 5, 30), "Kragujevac", null);

            var trkaci = new[] { ana, nikola, jelena, stefan, milica };
            if (trkaci.Any(t => t == null))
            {
                logger.LogWarning("Demo podaci nisu ubaceni: kreiranje demo trkaca nije uspelo.");
                return;
            }

            //zahtev na cekanju, da admin ima sta da odobri
            context.ZahteviOrganizatora.Add(new ZahtevOrganizatora
            {
                KorisnikID = stefan!.Id,
                DatumZahteva = danas.AddDays(-1),
                Status = StatusZahteva.NaCekanju,
                NazivPrimaoca = "AK Niš",
                RacunPrimaoca = "205000000000000027"
            });

            //dogadjaji prate prave trke iz razvojne baze (Green Gate Trail, Green Gate OCR, FunRun, KrugOCR);
            //datumi su relativni u odnosu na dan pokretanja, da stanje trka uvek ima smisla
            const string josanickaBanja = "Jošanička Banja, Kopaonik";
            const string opisJosanickeBanje =
                "Trail trka u srcu Jošaničke Banje idealna je za sve koji žele da iskuse čari trail trčanja, " +
                "bilo da su početnici ili iskusni rekreativci. Smeštena u podnožju Kopaonika, ova banja je " +
                "poznata po svojim lekovitim termalnim izvorima čija temperatura dostiže i do 78°C, što je " +
                "čini jednom od najtoplijih u Evropi.";

            //1) Green Gate Trail - zavrsena trka sa rezultatima
            var trail = new Dogadjaj
            {
                Naziv = "Green Gate Trail",
                Opis = "Trail trka u srcu Jošaničke Banje idealna je za sve koji žele da iskuse čari trail trčanja.",
                DatumOdrzavanja = danas.AddDays(-64),
                RokPrijave = danas.AddDays(-72),
                Lokacija = josanickaBanja,
                Slika = "/images/demo/green-gate-trail.jpg",
                TipTrke = TipTrke.Trail,
                Status = StatusDogadjaja.Zavrsen,
                BrojeviKonacni = true,
                DatumKreiranja = danas.AddDays(-160),
                OrganizatorID = organizator.Id
            };
            var trailFun = new Kategorija
            {
                Naziv = "FunRun", Distanca = 7, Kotizacija = 3000, MaksUcesnika = 500,
                PocetniStartniBroj = 1, Opis = opisJosanickeBanje, Dogadjaj = trail
            };
            var trailPeak = new Kategorija
            {
                Naziv = "PeakRun", Distanca = 15, Kotizacija = 3000, MaksUcesnika = 500,
                PocetniStartniBroj = 501, Opis = opisJosanickeBanje, Dogadjaj = trail
            };
            context.Dogadjaji.Add(trail);

            var datumPrijaveTrail = danas.AddDays(-90);
            DodajZavrsenuPrijavu(context, trailFun, ana!, organizator, 1, datumPrijaveTrail, new TimeSpan(0, 44, 18));
            DodajZavrsenuPrijavu(context, trailFun, nikola!, organizator, 2, datumPrijaveTrail, new TimeSpan(0, 38, 51));
            DodajZavrsenuPrijavu(context, trailFun, milica!, organizator, 3, datumPrijaveTrail, new TimeSpan(0, 52, 7));
            DodajZavrsenuPrijavu(context, trailPeak, jelena!, organizator, 501, datumPrijaveTrail, new TimeSpan(1, 47, 30));
            DodajZavrsenuPrijavu(context, trailPeak, stefan, organizator, 502, datumPrijaveTrail, new TimeSpan(1, 31, 12));

            //2) Green Gate OCR - zavrsena trka, uplate potvrdjene, rezultati jos nisu uvezeni
            //(organizator moze da isproba uvoz rezultata iz CSV/Excel fajla)
            var ocr = new Dogadjaj
            {
                Naziv = "Green Gate OCR",
                Opis = "Trka sa preprekama.",
                DatumOdrzavanja = danas.AddDays(-57),
                RokPrijave = danas.AddDays(-64),
                Lokacija = josanickaBanja,
                Slika = "/images/demo/green-gate-ocr.jpg",
                TipTrke = TipTrke.OCR,
                Status = StatusDogadjaja.Zavrsen,
                BrojeviKonacni = true,
                DatumKreiranja = danas.AddDays(-160),
                OrganizatorID = organizator.Id
            };
            var ocrKat = new Kategorija
            {
                Naziv = "OCR", Distanca = 8, Kotizacija = 4000, MaksUcesnika = 300,
                PocetniStartniBroj = 1, Opis = "Staza od 8 km sa preprekama.", Dogadjaj = ocr
            };
            //cenovni periodi kao u originalu: cena je rasla kako se priblizavao rok
            ocrKat.CenovniPeriodi.Add(new CenovniPeriod { DatumOd = danas.AddDays(-150), DatumDo = danas.AddDays(-136), Cena = 3500 });
            ocrKat.CenovniPeriodi.Add(new CenovniPeriod { DatumOd = danas.AddDays(-134), DatumDo = danas.AddDays(-103), Cena = 4000 });
            ocrKat.CenovniPeriodi.Add(new CenovniPeriod { DatumOd = danas.AddDays(-102), DatumDo = danas.AddDays(-74), Cena = 4500 });
            ocrKat.CenovniPeriodi.Add(new CenovniPeriod { DatumOd = danas.AddDays(-73), DatumDo = danas.AddDays(-64), Cena = 5000 });
            context.Dogadjaji.Add(ocr);

            int brojOcr = 1;
            foreach (var (trkac, iznos, daniPre) in new[] { (stefan, 3500m, 140), (nikola, 4000m, 110), (jelena, 4500m, 90) })
            {
                context.Prijave.Add(new Prijava
                {
                    Trkac = trkac, Kategorija = ocrKat, DatumPrijave = danas.AddDays(-daniPre),
                    IznosKotizacije = iznos, Status = StatusPrijave.Potvrdjena,
                    StatusPlacanja = StatusPlacanja.Placeno, DatumPlacanja = danas.AddDays(-daniPre + 1),
                    ReferenceTransakcije = "DEMO-UPLATA", StartniBroj = brojOcr++,
                    NazivPrimaoca = organizator.NazivPrimaoca, RacunPrimaoca = organizator.RacunPrimaoca
                });
            }

            //3) FunRun - nadolazeca trka, rok za prijave je istekao, startni brojevi su konacni
            var funRun = new Dogadjaj
            {
                Naziv = "FunRun",
                Opis = "Rekreativna ulična trka u Jošaničkoj Banji, na dve distance. " +
                       "Rok za prijave je istekao, startna lista je konačna.",
                DatumOdrzavanja = danas.AddDays(7),
                RokPrijave = danas.AddDays(-3),
                Lokacija = josanickaBanja,
                TipTrke = TipTrke.Ulicna,
                BrojeviKonacni = true,
                DatumKreiranja = danas.AddDays(-60),
                OrganizatorID = organizator.Id
            };
            var funRun10 = new Kategorija
            {
                Naziv = "FunRun", Distanca = 10, Kotizacija = 3500, MaksUcesnika = 200,
                PocetniStartniBroj = 1, Opis = "Kraća staza, 10 km.", Dogadjaj = funRun
            };
            var funRun15 = new Kategorija
            {
                Naziv = "PeakRun", Distanca = 15, Kotizacija = 3500, MaksUcesnika = 200,
                PocetniStartniBroj = 201, Opis = "Duža staza, 15 km.", Dogadjaj = funRun
            };
            context.Dogadjaji.Add(funRun);

            int brojFun = 1;
            foreach (var trkac in new[] { stefan, ana })
            {
                context.Prijave.Add(new Prijava
                {
                    Trkac = trkac, Kategorija = funRun10, DatumPrijave = danas.AddDays(-20),
                    IznosKotizacije = 3500, Status = StatusPrijave.Potvrdjena,
                    StatusPlacanja = StatusPlacanja.Placeno, DatumPlacanja = danas.AddDays(-19 + brojFun),
                    ReferenceTransakcije = "DEMO-UPLATA", StartniBroj = brojFun++,
                    NazivPrimaoca = organizator.NazivPrimaoca, RacunPrimaoca = organizator.RacunPrimaoca
                });
            }
            context.Prijave.Add(new Prijava
            {
                Trkac = nikola, Kategorija = funRun15, DatumPrijave = danas.AddDays(-15),
                IznosKotizacije = 3500, Status = StatusPrijave.Potvrdjena,
                StatusPlacanja = StatusPlacanja.Placeno, DatumPlacanja = danas.AddDays(-14),
                ReferenceTransakcije = "DEMO-UPLATA", StartniBroj = 201,
                NazivPrimaoca = organizator.NazivPrimaoca, RacunPrimaoca = organizator.RacunPrimaoca
            });

            //4) KrugOCR - nadolazeca trka, prijave otvorene, rani popust
            var krugOcr = new Dogadjaj
            {
                Naziv = "KrugOCR",
                Opis = "Prva OCR trka u krugu oko Jošaničke Banje. Prijave su otvorene, rana prijava je jeftinija.",
                DatumOdrzavanja = danas.AddDays(13),
                RokPrijave = danas.AddDays(6),
                Lokacija = josanickaBanja,
                TipTrke = TipTrke.OCR,
                DatumKreiranja = danas.AddDays(-30),
                OrganizatorID = organizator.Id
            };
            var krugKat = new Kategorija
            {
                Naziv = "FunRun", Distanca = 5, Kotizacija = 4000, MaksUcesnika = 450,
                PocetniStartniBroj = 1, Opis = "Staza od 5 km sa preprekama.", Dogadjaj = krugOcr
            };
            //rani popust traje do danas + 2, posle toga redovna cena
            //(drugi period namerno ne pocinje za tacno 3 dana, da PodsetnikServis ne salje mejlove odmah)
            krugKat.CenovniPeriodi.Add(new CenovniPeriod { DatumOd = danas.AddDays(-30), DatumDo = danas.AddDays(2), Cena = 3500 });
            krugKat.CenovniPeriodi.Add(new CenovniPeriod { DatumOd = danas.AddDays(4), DatumDo = danas.AddDays(6), Cena = 4000 });
            context.Dogadjaji.Add(krugOcr);

            //placena prijava sa privremenim brojem
            context.Prijave.Add(new Prijava
            {
                Trkac = nikola, Kategorija = krugKat, DatumPrijave = danas.AddDays(-6),
                IznosKotizacije = 3500, Status = StatusPrijave.Potvrdjena,
                StatusPlacanja = StatusPlacanja.Placeno, DatumPlacanja = danas.AddDays(-4),
                ReferenceTransakcije = "DEMO-UPLATA", StartniBroj = 1,
                NazivPrimaoca = organizator.NazivPrimaoca, RacunPrimaoca = organizator.RacunPrimaoca
            });
            //neplacene prijave: organizator moze da potvrdi uplatu, trkac vidi uplatnicu i QR kod
            foreach (var (trkac, daniPre) in new[] { (ana, 2), (jelena, 1) })
            {
                context.Prijave.Add(new Prijava
                {
                    Trkac = trkac, Kategorija = krugKat, DatumPrijave = danas.AddDays(-daniPre),
                    IznosKotizacije = 3500, Status = StatusPrijave.Podneta, StatusPlacanja = StatusPlacanja.Nije,
                    NazivPrimaoca = organizator.NazivPrimaoca, RacunPrimaoca = organizator.RacunPrimaoca
                });
            }

            await context.SaveChangesAsync();

            //plasmani za zavrsenu trku, isto kao posle uvoza rezultata
            IzracunajPlasmane(trailFun);
            IzracunajPlasmane(trailPeak);
            await context.SaveChangesAsync();

            logger.LogInformation("Demo podaci su ubaceni (lozinka za demo naloge: {Lozinka}).", DemoLozinka);
        }

        private static async Task<Korisnik?> NapraviKorisnika(UserManager<Korisnik> userManager,
            string email, string ime, string prezime, Pol pol, DateTime datumRodjenja, string grad, string? tim)
        {
            var postojeci = await userManager.FindByEmailAsync(email);
            if (postojeci != null)
                return postojeci;

            var korisnik = new Korisnik
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Ime = ime,
                Prezime = prezime,
                Pol = pol,
                DatumRodjenja = datumRodjenja,
                Grad = grad,
                Tim = tim,
                DatumRegistracije = DateTime.Today.AddDays(-150)
            };

            var rezultat = await userManager.CreateAsync(korisnik, DemoLozinka);
            if (!rezultat.Succeeded)
                return null;

            //isto kao pri registraciji: uloga Trkac i claim sa imenom za navbar
            await userManager.AddToRoleAsync(korisnik, "Trkac");
            await userManager.AddClaimAsync(korisnik, new Claim("Ime", korisnik.Ime));
            return korisnik;
        }

        private static void DodajZavrsenuPrijavu(AppDbContext context, Kategorija kategorija,
            Korisnik trkac, Korisnik organizator, int startniBroj, DateTime datumPrijave, TimeSpan vreme)
        {
            var prijava = new Prijava
            {
                Trkac = trkac,
                Kategorija = kategorija,
                DatumPrijave = datumPrijave,
                IznosKotizacije = kategorija.Kotizacija,
                Status = StatusPrijave.Potvrdjena,
                StatusPlacanja = StatusPlacanja.Placeno,
                DatumPlacanja = datumPrijave.AddDays(1),
                ReferenceTransakcije = "DEMO-UPLATA",
                StartniBroj = startniBroj,
                NazivPrimaoca = organizator.NazivPrimaoca,
                RacunPrimaoca = organizator.RacunPrimaoca,
                Rezultat = new Rezultat { Vreme = vreme, Zavrsio = true }
            };
            kategorija.Prijave.Add(prijava);
            context.Prijave.Add(prijava);
        }

        private static void IzracunajPlasmane(Kategorija kategorija)
        {
            var rezultati = kategorija.Prijave
                .Where(p => p.Rezultat != null && p.Rezultat.Zavrsio)   //DNF nema plasman
                .Select(p => p.Rezultat!)
                .OrderBy(r => r.Vreme)
                .ToList();

            int plasman = 1;
            foreach (var r in rezultati)
                r.Plasman = plasman++;

            foreach (var polGrupa in rezultati.GroupBy(r => r.Prijava!.Trkac!.Pol))
            {
                int plasmanPola = 1;
                foreach (var r in polGrupa.OrderBy(r => r.Vreme))
                    r.PlasmanPola = plasmanPola++;
            }
        }
    }
}
