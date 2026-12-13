using Domen;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace GreenGateRace1.Data
{
    public static class SeedPodaci
    {
        public static async Task InicijalizujAsync(
            UserManager<Korisnik> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration konfiguracija,
            ILogger logger)
        {
            //kreiraj uloge ako ne postoje
            string[] uloge = { "Admin", "Organizator", "Trkac" };
            foreach (var uloga in uloge)
            {
                if (!await roleManager.RoleExistsAsync(uloga))
                    await roleManager.CreateAsync(new IdentityRole(uloga));
            }

            //admin se pravi samo ako su email i lozinka podeseni u konfiguraciji
            string? adminEmail = konfiguracija["Admin:Email"];
            string? adminLozinka = konfiguracija["Admin:Lozinka"];

            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminLozinka))
            {
                logger.LogWarning(
                    "Admin nalog nije kreiran: podesite Admin:Email i Admin:Lozinka " +
                    "(User Secrets ili promenljive okruzenja).");
                return;
            }

             if (await userManager.FindByEmailAsync(adminEmail) != null)
               return;

            var admin = new Korisnik
            {
                UserName = adminEmail,
                Email = adminEmail,
                //ime i prezime se mogu podesiti u konfiguraciji, inace se koristi podrazumevano
                Ime = konfiguracija["Admin:Ime"] ?? "Admin",
                Prezime = konfiguracija["Admin:Prezime"] ?? "Administrator",
                DatumRodjenja = new DateTime(1990, 1, 1),
                EmailConfirmed = true
            };

            var rezultat = await userManager.CreateAsync(admin, adminLozinka);
            if (!rezultat.Succeeded)
            {
                foreach (var greska in rezultat.Errors)
                    logger.LogError("Kreiranje admina nije uspelo: {Opis}", greska.Description);
                return;
            }

            await userManager.AddToRoleAsync(admin, "Admin");
            // isti claim kao pri registraciji, da navbar prikaze "Zdravo, <ime>"
            await userManager.AddClaimAsync(admin, new Claim("Ime", admin.Ime));
        }
    }
}
