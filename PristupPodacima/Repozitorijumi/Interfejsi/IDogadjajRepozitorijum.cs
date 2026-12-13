using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima.Repozitorijumi.Interfejsi
{
    public interface IDogadjajRepozitorijum : IRepozitorijum<Dogadjaj>
    {
        IQueryable<Dogadjaj> VratiAktivne();
        IQueryable<Dogadjaj> VratiZaOrganizatora(string organizatorId);
        IQueryable<Dogadjaj> Pretrazi(string? naziv, TipTrke? tip, string? lokacija);
    }
}
