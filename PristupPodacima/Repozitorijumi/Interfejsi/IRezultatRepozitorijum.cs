using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima.Repozitorijumi.Interfejsi
{
    public interface IRezultatRepozitorijum : IRepozitorijum<Rezultat>
    {
        IQueryable<Rezultat> VratiZaKategoriju(int kategorijaId);
        IQueryable<Rezultat> VratiZaTrkaca(string trkacId);
    }
}
