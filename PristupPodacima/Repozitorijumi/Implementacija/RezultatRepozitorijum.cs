using Domen;
using Microsoft.EntityFrameworkCore;
using PristupPodacima.Repozitorijumi.Interfejsi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima.Repozitorijumi.Implementacija
{
    public class RezultatRepozitorijum : Repozitorijum<Rezultat>, IRezultatRepozitorijum
    {
        public RezultatRepozitorijum(AppDbContext context) : base(context) { }

        public IQueryable<Rezultat> VratiZaKategoriju(int kategorijaId) =>
            dbSet.Include(r => r.Prijava)
                  .ThenInclude(p => p!.Trkac)
                  .Where(r => r.Prijava!.KategorijaID == kategorijaId && r.Zavrsio)
                  .OrderBy(r => r.Vreme);

        public IQueryable<Rezultat> VratiZaTrkaca(string trkacId) =>
            dbSet.Include(r => r.Prijava)
                  .ThenInclude(p => p!.Kategorija)
                  .ThenInclude(k => k!.Dogadjaj)
                  .Where(r => r.Prijava!.TrkacID == trkacId)
                  .OrderByDescending(r => r.Prijava!.Kategorija!.Dogadjaj!.DatumOdrzavanja);
    }
}
