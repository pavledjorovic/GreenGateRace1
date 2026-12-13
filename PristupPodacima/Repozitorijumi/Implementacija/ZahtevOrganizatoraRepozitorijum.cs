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
    public class ZahtevOrganizatoraRepozitorijum : Repozitorijum<ZahtevOrganizatora>, IZahtevOrganizatoraRepozitorijum
    {
        public ZahtevOrganizatoraRepozitorijum(AppDbContext context) : base(context) { }

        public IQueryable<ZahtevOrganizatora> VratiNaCekanju() =>
            dbSet.Include(z => z.Korisnik)
                 .Where(z => z.Status == StatusZahteva.NaCekanju)
                 .OrderBy(z => z.DatumZahteva);

        public bool ImaAktivanZahtev(string korisnikId) =>
            dbSet.Any(z => z.KorisnikID == korisnikId && z.Status == StatusZahteva.NaCekanju);
    }
}
