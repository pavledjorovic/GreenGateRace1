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
    public class CenovniPeriodRepozitorijum : Repozitorijum<CenovniPeriod>, ICenovniPeriodRepozitorijum
    {
        public CenovniPeriodRepozitorijum(AppDbContext context) : base(context) { }

        public IQueryable<CenovniPeriod> VratiZaKategoriju(int kategorijaId) =>
            dbSet.Where(cp => cp.KategorijaID == kategorijaId)
                  .OrderBy(cp => cp.DatumOd);
    }

}
