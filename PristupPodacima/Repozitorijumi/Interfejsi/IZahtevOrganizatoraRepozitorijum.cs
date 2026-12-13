using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima.Repozitorijumi.Interfejsi
{
    public interface IZahtevOrganizatoraRepozitorijum : IRepozitorijum<ZahtevOrganizatora>
    {
        IQueryable<ZahtevOrganizatora> VratiNaCekanju();
        bool ImaAktivanZahtev(string korisnikId);
    }
}
