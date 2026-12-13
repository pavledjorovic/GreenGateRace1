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
                "Marko", "Petrović", Pol.Muski, new DateTime(1985, 3, 12), "Novi Sad", "Trail Klub NS");
            if (organizator == null)
            {
                logger.LogWarning("Demo podaci nisu ubaceni: kreiranje demo organizatora nije uspelo.");
                return;
            }
            await userManager.AddToRoleAsync(organizator, "Organizator");
            organizator.NazivPrimaoca = "Trail Klub NS";
            organizator.RacunPrimaoca = "160000000000000016";
            await userManager.UpdateAsync(organizator);

            var ana = await NapraviKorisnika(userManager, "ana@demo.rs",
                "Ana", "Jovanović", Pol.Zenski, new DateTime(1995, 7, 4), "Beograd", "BG Runners");
            var nikola = await NapraviKorisnika(userManager, "nikola@demo.rs",
                "Nikola", "Ilić", Pol.Muski, new DateTime(1990, 11, 20), "Beograd", null);
            var jelena = await NapraviKorisnika(userManager, "jelena@demo.rs",
                "Jelena", "Marković", Pol.Zenski, new DateTime(1998, 2, 15), "Novi Sad", "Trail Klub NS");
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

            //1) zavrsena trka sa rezultatima
            var fruska = new Dogadjaj
            {
                Naziv = "Fruškogorski trail (demo)",
                Opis = "Trail trka kroz Nacionalni park Fruška gora. Demo događaj sa unetim rezultatima.",
                DatumOdrzavanja = danas.AddDays(-45),
                RokPrijave = danas.AddDays(-50),
                Lokacija = "Fruška gora, Iriški venac",
                TipTrke = TipTrke.Trail,
                Status = StatusDogadjaja.Zavrsen,
                BrojeviKonacni = true,
                DatumKreiranja = danas.AddDays(-120),
                OrganizatorID = organizator.Id
            };
            var fruska12 = new Kategorija
            {
                Naziv = "12 km", Distanca = 12, Kotizacija = 1500, MaksUcesnika = 100,
                PocetniStartniBroj = 1, Opis = "Kraća staza, 450 m uspona.", Dogadjaj = fruska
            };
            var fruska25 = new Kategorija
            {
                Naziv = "25 km", Distanca = 25, Kotizacija = 2500, MaksUcesnika = 100,
                PocetniStartniBroj = 101, Opis = "Duža staza, 1100 m uspona.", Dogadjaj = fruska
            };
            context.Dogadjaji.Add(fruska);

            var datumPrijaveFruska = danas.AddDays(-70);
            DodajZavrsenuPrijavu(context, fruska12, ana!, organizator, 1, datumPrijaveFruska, new TimeSpan(1, 8, 42));
            DodajZavrsenuPrijavu(context, fruska12, nikola!, organizator, 2, datumPrijaveFruska, new TimeSpan(1, 2, 15));
            DodajZavrsenuPrijavu(context, fruska12, milica!, organizator, 3, datumPrijaveFruska, new TimeSpan(1, 15, 3));
            DodajZavrsenuPrijavu(context, fruska25, jelena!, organizator, 101, datumPrijaveFruska, new TimeSpan(2, 31, 50));
            DodajZavrsenuPrijavu(context, fruska25, stefan, organizator, 102, datumPrijaveFruska, new TimeSpan(2, 18, 7));

            //2) nadolazeca trka, prijave otvorene, sa cenovnim periodima i besplatnom kategorijom
            var polumaraton = new Dogadjaj
            {
                Naziv = "Polumaraton Dunavskim kejom (demo)",
                Opis = "Ulična trka pored Dunava. Prijave su otvorene, kategorija 21 km ima rani popust.",
                DatumOdrzavanja = danas.AddDays(40),
                RokPrijave = danas.AddDays(30),
                Lokacija = "Novi Sad, Sunčani kej",
                TipTrke = TipTrke.Polumaraton,
                DatumKreiranja = danas.AddDays(-20),
                OrganizatorID = organizator.Id
            };
            var polu5 = new Kategorija
            {
                Naziv = "5 km rekreativno", Distanca = 5, Kotizacija = 0, MaksUcesnika = 200,
                PocetniStartniBroj = 1, Opis = "Besplatna rekreativna trka.", Dogadjaj = polumaraton
            };
            var polu21 = new Kategorija
            {
                Naziv = "21 km", Distanca = 21.1, Kotizacija = 3000, MaksUcesnika = 300,
                PocetniStartniBroj = 501, Opis = "Polumaratonska staza, AIMS mereno.", Dogadjaj = polumaraton
            };
            //rani popust traje do danas + 10, posle toga redovna cena
            polu21.CenovniPeriodi.Add(new CenovniPeriod { DatumOd = danas.AddDays(-20), DatumDo = danas.AddDays(10), Cena = 2200 });
            polu21.CenovniPeriodi.Add(new CenovniPeriod { DatumOd = danas.AddDays(11), DatumDo = danas.AddDays(30), Cena = 3000 });
            context.Dogadjaji.Add(polumaraton);

            //besplatna prijava je odmah potvrdjena i ima broj
            context.Prijave.Add(new Prijava
            {
                Trkac = milica, Kategorija = polu5, DatumPrijave = danas.AddDays(-5),
                IznosKotizacije = 0, Status = StatusPrijave.Potvrdjena,
                StatusPlacanja = StatusPlacanja.Placeno, DatumPlacanja = danas.AddDays(-5),
                ReferenceTransakcije = "BESPLATNO", StartniBroj = 1
            });
            //placena prijava sa privremenim brojem
            context.Prijave.Add(new Prijava
            {
                Trkac = nikola, Kategorija = polu21, DatumPrijave = danas.AddDays(-6),
                IznosKotizacije = 2200, Status = StatusPrijave.Potvrdjena,
                StatusPlacanja = StatusPlacanja.Placeno, DatumPlacanja = danas.AddDays(-4),
                ReferenceTransakcije = "DEMO-UPLATA", StartniBroj = 501,
                NazivPrimaoca = organizator.NazivPrimaoca, RacunPrimaoca = organizator.RacunPrimaoca
            });
            //neplacene prijave: organizator moze da potvrdi uplatu, trkac vidi uplatnicu i QR kod
            context.Prijave.Add(new Prijava
            {
                Trkac = ana, Kategorija = polu21, DatumPrijave = danas.AddDays(-2),
                IznosKotizacije = 2200, Status = StatusPrijave.Podneta, StatusPlacanja = StatusPlacanja.Nije,
                NazivPrimaoca = organizator.NazivPrimaoca, RacunPrimaoca = organizator.RacunPrimaoca
            });
            context.Prijave.Add(new Prijava
            {
                Trkac = jelena, Kategorija = polu21, DatumPrijave = danas.AddDays(-1),
                IznosKotizacije = 2200, Status = StatusPrijave.Podneta, StatusPlacanja = StatusPlacanja.Nije,
                NazivPrimaoca = organizator.NazivPrimaoca, RacunPrimaoca = organizator.RacunPrimaoca
            });

            //3) nadolazeca trka, prijave zatvorene, brojevi konacni
            var nocna = new Dogadjaj
            {
                Naziv = "Noćna trka Petrovaradin (demo)",
                Opis = "Večernja ulična trka. Rok za prijave je istekao, startna lista je konačna.",
                DatumOdrzavanja = danas.AddDays(7),
                RokPrijave = danas.AddDays(-3),
                Lokacija = "Petrovaradinska tvrđava",
                TipTrke = TipTrke.Ulicna,
                BrojeviKonacni = true,
                DatumKreiranja = danas.AddDays(-60),
                OrganizatorID = organizator.Id
            };
            var nocna10 = new Kategorija
            {
                Naziv = "10 km", Distanca = 10, Kotizacija = 1800, MaksUcesnika = 150,
                PocetniStartniBroj = 1, Dogadjaj = nocna
            };
            context.Dogadjaji.Add(nocna);

            int broj = 1;
            foreach (var trkac in new[] { stefan, ana, nikola })
            {
                context.Prijave.Add(new Prijava
                {
                    Trkac = trkac, Kategorija = nocna10, DatumPrijave = danas.AddDays(-20),
                    IznosKotizacije = 1800, Status = StatusPrijave.Potvrdjena,
                    StatusPlacanja = StatusPlacanja.Placeno, DatumPlacanja = danas.AddDays(-19 + broj),
                    ReferenceTransakcije = "DEMO-UPLATA", StartniBroj = broj++,
                    NazivPrimaoca = organizator.NazivPrimaoca, RacunPrimaoca = organizator.RacunPrimaoca
                });
            }

            await context.SaveChangesAsync();

            //plasmani za zavrsenu trku, isto kao posle uvoza rezultata
            IzracunajPlasmane(fruska12);
            IzracunajPlasmane(fruska25);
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
