# GreenGateRace (Raceplace)

Veb aplikacija za organizaciju trka i prijavu trkača. Organizatori objavljuju događaje sa kategorijama i cenama, trkači se prijavljuju i plaćaju kotizaciju putem uplatnice sa QR kodom, a posle trke organizator uvozi rezultate iz CSV ili Excel fajla.

## Tehnologije

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8 + SQL Server (LocalDB)
- ASP.NET Core Identity (uloge: Admin, Organizator, Trkac)
- MailKit (slanje mejlova), QRCoder (QR kod za uplatu), ClosedXML (uvoz rezultata iz Excel-a)
- Bootstrap 5

## Struktura rešenja

- `Domen` - domenske klase (Dogadjaj, Kategorija, Prijava, Rezultat, Korisnik...)
- `PristupPodacima` - `AppDbContext`, migracije, repozitorijumi i Unit of Work (`JedinicaPosla`)
- `GreenGateRace1` - MVC aplikacija: kontroleri, view-ovi, view modeli i servisi

## Preduslovi

- Visual Studio 2022 (sa "ASP.NET and web development" workload-om) ili .NET 8 SDK
- SQL Server LocalDB (instalira se uz Visual Studio)

## Pokretanje

1. Otvoriti `GreenGateRace1.sln` u Visual Studio-u.
2. Postaviti `GreenGateRace1` kao startup projekat.
3. Pokrenuti aplikaciju (F5).

Pri prvom pokretanju aplikacija sama:

- napravi bazu `GreenGateRaceDB` na LocalDB-u i primeni sve migracije,
- napravi uloge i admin nalog,
- ubaci demo podatke (samo u Development okruženju i samo ako je baza prazna).

Ručno pokretanje migracija nije potrebno. Ko želi, može i ručno:

```
dotnet ef database update --project PristupPodacima --startup-project GreenGateRace1
```

## Demo nalozi

| Uloga | Email | Lozinka |
|---|---|---|
| Admin | admin@demo.rs | Admin123 |
| Organizator | organizator@demo.rs | Demo123 |
| Trkač | ana@demo.rs | Demo123 |
| Trkač | nikola@demo.rs | Demo123 |
| Trkač | jelena@demo.rs | Demo123 |
| Trkač (poslao zahtev za organizatora) | stefan@demo.rs | Demo123 |
| Trkač | milica@demo.rs | Demo123 |

Ovo su izmišljeni podaci samo za demonstraciju. Admin nalog se čita iz `appsettings.Development.json` (`Admin:Email`, `Admin:Lozinka`).

## Demo podaci

Svi događaji se održavaju u Jošaničkoj Banji (Kopaonik). Datumi se računaju od dana pokretanja aplikacije, pa je stanje trka uvek isto.

- **Green Gate Trail** - završena trail trka (FunRun 7 km i PeakRun 15 km) sa rezultatima i rang listom (ukupno i po polu).
- **Green Gate OCR** - završena trka sa preprekama. Uplate su potvrđene, a rezultati još nisu uneti, pa organizator može da isproba uvoz rezultata. Kategorija ima cenovne periode (cena je rasla kako se bližio rok).
- **FunRun** - nadolazeća trka (10 km i 15 km). Rok za prijave je istekao, startni brojevi su konačni.
- **KrugOCR** - nadolazeća trka, prijave su otvorene i važi rani popust. Ana i Jelena imaju neplaćene prijave, pa se mogu videti uplatnica i QR kod, a organizator može da potvrdi uplatu.
- Zahtev za organizatora od korisnika Stefan čeka na odobrenje admina.

Za probu uvoza rezultata za Green Gate OCR može se koristiti CSV:

```
email,vreme
stefan@demo.rs,1:05:12
nikola@demo.rs,0:58:40
jelena@demo.rs,DNF
```

## Kotizacija i cenovni periodi

Organizator može za svaku kategoriju da odredi periode sa različitom cenom. Ako za neki dan nema perioda, važi osnovna kotizacija.

- Trkač plaća cenu koja važi **na dan uplate**, a ne na dan prijave. Dok prijava nije plaćena, uplatnica i QR kod prikazuju trenutnu cenu.
- Ako se cena menja do roka za prijavu, trkač vidi sve preostale cene na uplatnici i u mejlu potvrde.
- Pri potvrdi uplate organizator unosi datum uplate sa izvoda. Iznos se tada računa za taj dan i više se ne menja.

## Šta se može isprobati

- **Trkač:** registracija, prijava na trku, pregled uplatnice i QR koda, profil sa istorijom trka, poređenje sa drugim trkačem, javni profil.
- **Organizator:** kreiranje i izmena događaja i kategorija, cenovni periodi, startna lista, potvrda uplate, uvoz rezultata (CSV ili .xlsx: kolona 1 email, kolona 2 vreme u formatu `h:mm:ss` ili `DNF`).
- **Admin:** odobravanje ili odbijanje zahteva za organizatora, pregled organizatora i njihovih računa za uplatu.

## Konfiguracija

Podešavanja se nalaze u `GreenGateRace1/appsettings.json`:

- `ConnectionStrings:DefaultConnection` - konekcija ka bazi (podrazumevano LocalDB)
- `EmailPodesavanja` - SMTP server za slanje mejlova (podrazumevano Mailtrap sandbox)
- `Platforma:Naziv` - naziv platforme koji se prikazuje u mejlovima

Lozinke se ne čuvaju u repozitorijumu. Za slanje mejlova potrebno je uneti SMTP kredencijale preko User Secrets:

```
cd GreenGateRace1
dotnet user-secrets set "EmailPodesavanja:Username" "<korisnicko-ime>"
dotnet user-secrets set "EmailPodesavanja:Password" "<lozinka>"
```

Bez SMTP kredencijala aplikacija radi normalno, samo se mejlovi (potvrda prijave, podsetnici) ne šalju, a greška se upisuje u log.

Na isti način se mogu promeniti i admin podaci (`Admin:Email`, `Admin:Lozinka`, `Admin:Ime`, `Admin:Prezime`).

## Pozadinski servisi

- `ZatvaranjePrijavaServis` - posle isteka roka za prijave dodeljuje konačne startne brojeve po redosledu uplate i označava održane trke kao završene.
- `PodsetnikServis` - šalje podsetnik trkačima sa neplaćenom prijavom 3 dana pre poskupljenja kotizacije.
