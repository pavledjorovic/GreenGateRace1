using PristupPodacima.Repozitorijumi.Interfejsi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PristupPodacima.JedinicaPosla
{
    public interface IJedinicaPosla : IDisposable
    {
        IDogadjajRepozitorijum DogadjajRepozitorijum { get; }
        IKategorijaRepozitorijum KategorijaRepozitorijum { get; }
        IPrijavaRepozitorijum PrijavaRepozitorijum { get; }
        IRezultatRepozitorijum RezultatRepozitorijum { get; }
        ICenovniPeriodRepozitorijum CenovniPeriodRepozitorijum { get; }
        IZahtevOrganizatoraRepozitorijum ZahtevOrganizatoraRepozitorijum { get; }
        void SacuvajPromene();
    }
}
