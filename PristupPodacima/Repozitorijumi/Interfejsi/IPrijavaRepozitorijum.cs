using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima.Repozitorijumi.Interfejsi
{
    public interface IPrijavaRepozitorijum : IRepozitorijum<Prijava>
    {
        IQueryable<Prijava> VratiZaTrkaca(string trkacId);
        IQueryable<Prijava> VratiZaKategoriju(int kategorijaId);
        IQueryable<Prijava> VratiZaDogadjaj(int dogadjajId);
        bool VecPrijavljen(string trkacId, int kategorijaId);
    }
}
