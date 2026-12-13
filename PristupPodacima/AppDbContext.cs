using Domen;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima
{
    public class AppDbContext : IdentityDbContext<Korisnik>
    {
        public DbSet<Dogadjaj> Dogadjaji { get; set; }
        public DbSet<Kategorija> Kategorije { get; set; }
        public DbSet<Prijava> Prijave { get; set; }
        public DbSet<Rezultat> Rezultati { get; set; }
        public DbSet<CenovniPeriod> CenovniPeriodi { get; set; }
        public DbSet<ZahtevOrganizatora> ZahteviOrganizatora { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Dogadjaj>()
                .HasOne(d => d.Organizator)
                .WithMany()
                .HasForeignKey(d => d.OrganizatorID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Kategorija>()
                .HasOne(k => k.Dogadjaj)
                .WithMany(d => d.Kategorije)
                .HasForeignKey(k => k.DogadjajID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Prijava>()
                .HasOne(p => p.Kategorija)
                .WithMany(k => k.Prijave)
                .HasForeignKey(p => p.KategorijaID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Prijava>()
                .HasOne(p => p.Trkac)
                .WithMany()
                .HasForeignKey(p => p.TrkacID)
                .OnDelete(DeleteBehavior.Restrict);

            // Prijava Rezultat (1:1)
            modelBuilder.Entity<Rezultat>()
                .HasOne(r => r.Prijava)
                .WithOne(p => p.Rezultat)
                .HasForeignKey<Rezultat>(r => r.PrijavaID)
                .OnDelete(DeleteBehavior.Cascade);
            // Decimal preciznost
            modelBuilder.Entity<Kategorija>()
                .Property(k => k.Kotizacija)
                .HasColumnType("decimal(10,2)");

            //kategorija  cenovniPeriodi
            modelBuilder.Entity<CenovniPeriod>()
                .HasOne(cp => cp.Kategorija)
                .WithMany(k => k.CenovniPeriodi)
                .HasForeignKey(cp => cp.KategorijaID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CenovniPeriod>()
                .Property(cp => cp.Cena)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<CenovniPeriod>().ToTable("CenovniPeriod");

            modelBuilder.Entity<Prijava>()
                .Property(p => p.IznosKotizacije)
                .HasColumnType("decimal(10,2)");

            //zahtev
            modelBuilder.Entity<ZahtevOrganizatora>()
                .HasOne(z => z.Korisnik)
                .WithMany()
                .HasForeignKey(z => z.KorisnikID)
                .OnDelete(DeleteBehavior.Cascade);

            // isti startni broj ne sme da se dodeli dvaput u istoj kategoriji
            //ovo je sigurnost na nivou baze i čak i da kod pogreši, baza odbija dupli broj
            //filter IS NOT NULL je potreban jer mnogo prijava nema broj,
            //a NULL vrednosti ne smeju da se računaju kao duplikati.
            modelBuilder.Entity<Prijava>()
                .HasIndex(p => new { p.KategorijaID, p.StartniBroj })
                .IsUnique()
                .HasFilter("[StartniBroj] IS NOT NULL");

            //isti trkac ne moze imati dve aktivne prijave za istu kategoriju
            //otkazana prijava ne racuna (Status 2= Otkazana), pa se moze prijaviti ponovo
            modelBuilder.Entity<Prijava>()
                .HasIndex(p => new { p.TrkacID, p.KategorijaID })
                .IsUnique()
                .HasFilter("[Status] <> 2");

            // Nazivi tabela
            modelBuilder.Entity<Dogadjaj>().ToTable("Dogadjaj");
            modelBuilder.Entity<Kategorija>().ToTable("Kategorija");
            modelBuilder.Entity<Prijava>().ToTable("Prijava");
            modelBuilder.Entity<Rezultat>().ToTable("Rezultat");
            modelBuilder.Entity<Korisnik>().ToTable("Korisnik");
            modelBuilder.Entity<ZahtevOrganizatora>().ToTable("ZahtevOrganizatora");
        }
    }
}
