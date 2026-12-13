using Microsoft.EntityFrameworkCore;
using PristupPodacima.Repozitorijumi.Interfejsi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima.Repozitorijumi.Implementacija
{
    public class Repozitorijum<T> : IRepozitorijum<T> where T : class
    {
        protected readonly AppDbContext context;
        protected readonly DbSet<T> dbSet;

        public Repozitorijum(AppDbContext context)
        {
            this.context = context;
            dbSet = context.Set<T>();
        }
        public IQueryable<T> VratiSve() => dbSet.AsQueryable();
        public T? Vrati(int id) => dbSet.Find(id);
        public void Dodaj(T entitet) => dbSet.Add(entitet);
        public void Izmeni(T entitet) => dbSet.Update(entitet);
        public void Obrisi(T entitet) => dbSet.Remove(entitet);
    }
}
