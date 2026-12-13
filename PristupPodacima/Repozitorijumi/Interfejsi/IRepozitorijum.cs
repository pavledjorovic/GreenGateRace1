using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima.Repozitorijumi.Interfejsi
{
    public interface IRepozitorijum<T> where T : class
    {
        IQueryable<T> VratiSve();
        T? Vrati(int id);
        void Dodaj(T entitet);
        void Izmeni(T entitet);
        void Obrisi(T entitet);
    }
}
