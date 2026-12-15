using Domen;
using Microsoft.EntityFrameworkCore;
using PristupPodacima;

namespace GreenGateRace1.Servisi
{
    public class PodsetnikServis : BackgroundService
    {
        private readonly IServiceProvider serviceProvider;
        private readonly ILogger<PodsetnikServis> logger;

        public PodsetnikServis(IServiceProvider serviceProvider, ILogger<PodsetnikServis> logger)
        {
            this.serviceProvider = serviceProvider;
            this.logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProveriPodsetnike();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Greška u PodsetnikServis.");
                }

                // Sacekaj npr 24 sata do sledece provere
                //TimeSpan.FromMinutes(1)
                await Task.Delay(TimeSpan.FromHours(12), stoppingToken);
            }
        }

        private async Task ProveriPodsetnike()
        {
            // Background servis mora da kreira svoj scope za DbContext
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var emailServis = scope.ServiceProvider.GetRequiredService<IEmailServis>();
            var platforma = scope.ServiceProvider
                 .GetRequiredService<Microsoft.Extensions.Options.IOptions<PlatformaPodesavanja>>().Value;

            DateTime za3Dana = DateTime.Now.Date.AddDays(3);

            // Nadji sve cenovne periode koji pocinju za tacno 3 dana
            var periodi = await context.CenovniPeriodi
                .Include(cp => cp.Kategorija)
                    .ThenInclude(k => k!.Dogadjaj)
                .Where(cp => cp.DatumOd.Date == za3Dana)
                .ToListAsync();

            foreach (var period in periodi)
            {
                // Nadji neplaćene prijave za ovu kategoriju
                var prijave = await context.Prijave
                    .Include(p => p.Trkac)
                    .Include(p => p.Kategorija)
                        .ThenInclude(k => k!.Dogadjaj)
                    .Include(p => p.Kategorija)
                        .ThenInclude(k => k!.CenovniPeriodi)
                    .Where(p => p.KategorijaID == period.KategorijaID &&
                                p.StatusPlacanja != StatusPlacanja.Placeno &&
                                p.Status != StatusPrijave.Otkazana &&
                                p.PoslednjiPodsetnikPeriodID != period.CenovniPeriodID)
                    .ToListAsync();

                foreach (var prijava in prijave)
                {
                    if (prijava.Trkac?.Email == null) continue;

                    //mejl najavljuje poskupljenje, pa se ne salje ako cena ostaje ista ili pada
                    if (prijava.IznosNaDan(period.DatumOd) <= prijava.IznosNaDan(DateTime.Today)) continue;

                    try
                    {
                        await PosaljiPodsetnik(emailServis, prijava, period, platforma.Naziv);

                        //pamtimo odmah po slanju: pad kasnije ne sme da izazove ponovno slanje
                        //onima kojima je mejl vec stigao
                        // Zapamti da je podsetnik poslat za ovaj period
                        prijava.PoslednjiPodsetnikPeriodID = period.CenovniPeriodID;
                        await context.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Podsetnik za prijavu {PrijavaID} nije poslat.", prijava.PrijavaID);
                    }
                }
            }

            logger.LogInformation("Podsetnici provereni: {Broj} perioda.", periodi.Count);
        }

        private async Task PosaljiPodsetnik(IEmailServis emailServis, Prijava prijava, CenovniPeriod period, string nazivPlatforme)
        {
            string htmlSadrzaj = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                <div style='background: #ffc107; color: #000; padding: 20px; text-align: center;'>
                    <h1 style='margin: 0;'>Cena uskoro raste!</h1>
                </div>
                <div style='padding: 20px; background: #f8f9fa;'>
                    <p>Zdravo <strong>{prijava.Trkac!.ImePrezime}</strong>,</p>
                    <p>Podsećamo vas da još niste platili kotizaciju za trku 
                       <strong>{prijava.Kategorija?.Dogadjaj?.Naziv}</strong> 
                       (kategorija {prijava.Kategorija?.Naziv}).</p>
                    <div style='background: #fff3cd; border: 1px solid #ffc107; padding: 15px; margin: 20px 0; border-radius: 5px;'>
                        <p style='margin: 0;'><strong>Za samo 3 dana</strong>, od 
                        {period.DatumOd:dd.MM.yyyy}, cena kotizacije raste na 
                        <strong>{period.Cena:N2} RSD</strong>.</p>
                    </div>
                    <p>Platite sada da biste zadržali trenutnu, nižu cenu!</p>
                    <p style='color: #6c757d; font-size: 14px;'>Poziv na broj: 00-{prijava.PrijavaID:D6}</p>
                </div>
                <div style='background: #212529; color: white; padding: 15px; text-align: center; font-size: 12px;'>
                     © {DateTime.Now.Year} {nazivPlatforme}
                </div>
            </div>";

            await emailServis.PosaljiAsync(
                prijava.Trkac.Email!,
                prijava.Trkac.ImePrezime,
                $"Cena raste za 3 dana - {prijava.Kategorija?.Dogadjaj?.Naziv}",
                htmlSadrzaj);
        }
    }
}
