using Domen;
using GreenGateRace1.Data;
using GreenGateRace1.Servisi;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PristupPodacima;
using PristupPodacima.JedinicaPosla;

var builder = WebApplication.CreateBuilder(args);

//baza podataka
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Identity
builder.Services.AddIdentity<Korisnik, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    //zakljucavanje naloga posle previse pogresnih lozinki
    //zakljucavanje ima manu da drugi korisnici mogu da zakljucaju tudji profil 
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddErrorDescriber<GreenGateRace1.Servisi.SrpskiIdentityErrorDescriber>()
.AddDefaultTokenProviders();
//cookie podešavanja
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Nalog/Prijava";
    options.AccessDeniedPath = "/Nalog/Zabranjen";
});

//Jedinica posla
builder.Services.AddScoped<IJedinicaPosla, JedinicaPosla>();

//MVC
//builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews(options =>
{
    //svakiPOST/Put/Delete mora da nosi antiforgery token
    //za bezbednost
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

//Email
builder.Services.Configure<GreenGateRace1.Servisi.EmailPodesavanja>(
    builder.Configuration.GetSection("EmailPodesavanja"));
builder.Services.AddScoped<GreenGateRace1.Servisi.IEmailServis, GreenGateRace1.Servisi.EmailServis>();
builder.Services.AddScoped<GreenGateRace1.Servisi.QrKodServis>();

//mejl podsetnik
builder.Services.AddHostedService<PodsetnikServis>();
//zatvaranje prijava i konacni startni brojevi
builder.Services.AddHostedService<ZatvaranjePrijavaServis>();

//servis za slike
builder.Services.AddScoped<GreenGateRace1.Servisi.FajlServis>();
//servis vlasnistvo
builder.Services.AddScoped<GreenGateRace1.Servisi.VlasnistvoServis>();
//startni broj
builder.Services.AddScoped<GreenGateRace1.Servisi.StartniBrojServis>();
//platforma
builder.Services.Configure<GreenGateRace1.Servisi.PlatformaPodesavanja>(
    builder.Configuration.GetSection("Platforma"));

//seed
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        //primeni migracije koje jos nisu u bazi (ako baza ne postoji, napravi je)
        var context = services.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();

        var userManager = services.GetRequiredService<UserManager<Korisnik>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        await SeedPodaci.InicijalizujAsync(userManager, roleManager, builder.Configuration, logger);

        //demo podaci samo u Development okruzenju i samo ako je baza prazna
        if (app.Environment.IsDevelopment())
            await DemoPodaci.InicijalizujAsync(userManager, context, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Greška pri migraciji ili seed-u baze.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();