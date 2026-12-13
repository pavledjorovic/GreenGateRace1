using Domen;
using Microsoft.EntityFrameworkCore;
using PristupPodacima;

namespace GreenGateRace1.Servisi
{
    public class ZatvaranjePrijavaServis : BackgroundService
    {
        private readonly IServiceProvider serviceProvider;
        private readonly ILogger<ZatvaranjePrijavaServis> logger;

        public ZatvaranjePrijavaServis(
            IServiceProvider serviceProvider,
            ILogger<ZatvaranjePrijavaServis> logger)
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
                    await ZatvoriIstekleDogadjaje(stoppingToken);
                    await OznaciZavrsene(stoppingToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Greška u ZatvaranjePrijavaServis");
                }

                await Task.Delay(TimeSpan.FromHours(6), stoppingToken);
            }
        }

        private async Task ZatvoriIstekleDogadjaje(CancellationToken token)
        {
            //Background servis mora da kreira svoj scope za DbContext
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            DateTime danas = DateTime.Now.Date;

            //rok prijave vazi do kraja tog dana, pa je istekao kad je RokPrijave pre danas
            // Dogadjaji koji su vec odrzani se preskacu 
            var dogadjaji = await context.Dogadjaji
                .Include(d => d.Kategorije)
                    .ThenInclude(k => k.Prijave)
                .Where(d => !d.BrojeviKonacni
                         && d.Status != StatusDogadjaja.Otkazan
                         && d.DatumOdrzavanja >= danas
                         && d.RokPrijave.Date < danas)
                .ToListAsync(token);

            foreach (var dogadjaj in dogadjaji)
            {
                await using var transakcija = await context.Database.BeginTransactionAsync(token);
                /*
                //otkazi neplacene i skini sve brojeve
                int otkazano = 0;
                foreach (var kategorija in dogadjaj.Kategorije)
                {
                    foreach (var prijava in kategorija.Prijave)
                    {
                        if (prijava.Status != StatusPrijave.Otkazana &&
                            prijava.StatusPlacanja != StatusPlacanja.Placeno)
                        {
                            prijava.Status = StatusPrijave.Otkazana;
                            otkazano++;
                        }

                        prijava.StartniBroj = null;
                    }
                }
                await context.SaveChangesAsync(token);*/

                //skinuo privremene brojeve da se dodele ispocetka, redom po vremenu placanja
                //neplacene prijave se ne otkazuju, organizator ih moze potvrditi do dana trke
                foreach (var kategorija in dogadjaj.Kategorije)
                {
                    foreach (var prijava in kategorija.Prijave)
                    {
                        prijava.StartniBroj = null;
                    }
                }
                await context.SaveChangesAsync(token);

                //placeni dobijaju brojeve redom po vremenu placanja
                foreach (var kategorija in dogadjaj.Kategorije)
                {
                    if (kategorija.PocetniStartniBroj == null)
                    {
                        logger.LogWarning(
                            "Kategorija {Kategorija} nema opseg startnih brojeva, brojevi nisu dodeljeni.",
                            kategorija.Naziv);
                        continue;
                    }

                    var placene = kategorija.Prijave
                        .Where(p => p.Status != StatusPrijave.Otkazana &&
                                    p.StatusPlacanja == StatusPlacanja.Placeno)
                        .OrderBy(p => p.DatumPlacanja ?? DateTime.MaxValue)
                        .ThenBy(p => p.PrijavaID)
                        .ToList();

                    int broj = kategorija.PocetniStartniBroj.Value;
                    int kraj = kategorija.PoslednjiStartniBroj!.Value;

                    foreach (var prijava in placene)
                    {
                        if (broj > kraj)
                        {
                            logger.LogWarning(
                                "Kategorija {Kategorija}: ima više plaćenih prijava nego brojeva u opsegu.",
                                kategorija.Naziv);
                            break;
                        }

                        prijava.StartniBroj = broj++;
                    }
                }

                dogadjaj.BrojeviKonacni = true;
                await context.SaveChangesAsync(token);
                await transakcija.CommitAsync(token);

                logger.LogInformation(
                 "Prijave zatvorene za događaj {Dogadjaj}.",
                dogadjaj.Naziv);
            }
        }
        //dogadjaji ciji je datum proslo dobijaju status Zavrsen
        private async Task OznaciZavrsene(CancellationToken token)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            DateTime danas = DateTime.Now.Date;

            var zavrseni = await context.Dogadjaji
                .Where(d => d.DatumOdrzavanja < danas
                         && d.Status != StatusDogadjaja.Otkazan
                         && d.Status != StatusDogadjaja.Zavrsen)
                .ToListAsync(token);

            foreach (var dogadjaj in zavrseni)
                dogadjaj.Status = StatusDogadjaja.Zavrsen;

            if (zavrseni.Count > 0)
            {
                await context.SaveChangesAsync(token);
                logger.LogInformation("Označeno kao završeno: {Broj} događaja.", zavrseni.Count);
            }
        }
    }
}
