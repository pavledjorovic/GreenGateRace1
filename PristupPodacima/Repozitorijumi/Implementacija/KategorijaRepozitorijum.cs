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
    public class KategorijaRepozitorijum : Repozitorijum<Kategorija>, IKategorijaRepozitorijum
    {
        public KategorijaRepozitorijum(AppDbContext context) : base(context) { }

        public IQueryable<Kategorija> VratiZaDogadjaj(int dogadjajId) =>
            dbSet.Include(k => k.Prijave)
                  .Where(k => k.DogadjajID == dogadjajId)
                  .OrderBy(k => k.Distanca);
    }
}
