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
    public class PrijavaRepozitorijum : Repozitorijum<Prijava>, IPrijavaRepozitorijum
    {
        public PrijavaRepozitorijum(AppDbContext context) : base(context) { }

        public IQueryable<Prijava> VratiZaTrkaca(string trkacId) =>
            dbSet.Include(p => p.Kategorija)
                  .ThenInclude(k => k!.Dogadjaj)
                  .Include(p => p.Rezultat)
                  .Where(p => p.TrkacID == trkacId)
                  .OrderByDescending(p => p.DatumPrijave);

        public IQueryable<Prijava> VratiZaKategoriju(int kategorijaId) =>
            dbSet.Include(p => p.Trkac)
                  .Include(p => p.Rezultat)
                  .Where(p => p.KategorijaID == kategorijaId)
                  .OrderBy(p => p.DatumPrijave);

        public IQueryable<Prijava> VratiZaDogadjaj(int dogadjajId) =>
            dbSet.Include(p => p.Trkac)
                  .Include(p => p.Kategorija)
                  .Include(p => p.Rezultat)
                  .Where(p => p.Kategorija!.DogadjajID == dogadjajId)
                  .OrderBy(p => p.Kategorija!.Naziv)
                  .ThenBy(p => p.DatumPrijave);

        public bool VecPrijavljen(string trkacId, int kategorijaId) =>
            dbSet.Any(p => p.TrkacID == trkacId &&
                            p.KategorijaID == kategorijaId &&
                            p.Status != StatusPrijave.Otkazana);
    }
}
