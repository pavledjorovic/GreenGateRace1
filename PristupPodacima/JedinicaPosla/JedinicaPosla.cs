using PristupPodacima.Repozitorijumi.Implementacija;
using PristupPodacima.Repozitorijumi.Interfejsi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima.JedinicaPosla
{
    public class JedinicaPosla : IJedinicaPosla
    {
        private readonly AppDbContext context;

        public IDogadjajRepozitorijum DogadjajRepozitorijum { get; }
        public IKategorijaRepozitorijum KategorijaRepozitorijum { get; }
        public IPrijavaRepozitorijum PrijavaRepozitorijum { get; }
        public IRezultatRepozitorijum RezultatRepozitorijum { get; }
        public ICenovniPeriodRepozitorijum CenovniPeriodRepozitorijum { get; }
        public IZahtevOrganizatoraRepozitorijum ZahtevOrganizatoraRepozitorijum { get; }

        public JedinicaPosla(AppDbContext context)
        {
            this.context = context;
            DogadjajRepozitorijum = new DogadjajRepozitorijum(context);
            KategorijaRepozitorijum = new KategorijaRepozitorijum(context);
            PrijavaRepozitorijum = new PrijavaRepozitorijum(context);
            RezultatRepozitorijum = new RezultatRepozitorijum(context);
            CenovniPeriodRepozitorijum = new CenovniPeriodRepozitorijum(context);
            ZahtevOrganizatoraRepozitorijum = new ZahtevOrganizatoraRepozitorijum(context);
        }

        public void SacuvajPromene() => context.SaveChanges();

        public void Dispose() => context.Dispose();
    }
}
