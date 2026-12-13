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
    public class DogadjajRepozitorijum : Repozitorijum<Dogadjaj>, IDogadjajRepozitorijum
    {
        public DogadjajRepozitorijum(AppDbContext context) : base(context) { }

        public IQueryable<Dogadjaj> VratiAktivne() =>
            dbSet.Include(d => d.Organizator)
                  .Include(d => d.Kategorije)
                 .Where(d => (d.Status == StatusDogadjaja.PrijaveOtvorene ||
                              d.Status == StatusDogadjaja.Nadolazeci)
                              && d.DatumOdrzavanja >= DateTime.Today)
                  .OrderBy(d => d.DatumOdrzavanja);

        public IQueryable<Dogadjaj> VratiZaOrganizatora(string organizatorId) =>
            dbSet.Include(d => d.Kategorije)
                  .Where(d => d.OrganizatorID == organizatorId)
                  .OrderByDescending(d => d.DatumOdrzavanja);

        public IQueryable<Dogadjaj> Pretrazi(string? naziv, TipTrke? tip, string? lokacija)
        {
            var upit = dbSet.Include(d => d.Organizator)
                             .Include(d => d.Kategorije)
                             .AsQueryable();

            if (!string.IsNullOrWhiteSpace(naziv))
                upit = upit.Where(d => d.Naziv.Contains(naziv));

            if (tip.HasValue)
                upit = upit.Where(d => d.TipTrke == tip.Value);

            if (!string.IsNullOrWhiteSpace(lokacija))
                upit = upit.Where(d => d.Lokacija.Contains(lokacija));

            return upit.OrderBy(d => d.DatumOdrzavanja);
        }
    }
}
