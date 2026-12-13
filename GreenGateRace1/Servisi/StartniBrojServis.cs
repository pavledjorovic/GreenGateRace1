using Domen;
using PristupPodacima.JedinicaPosla;

namespace GreenGateRace1.Servisi
{
    public class StartniBrojServis
    {
        private readonly IJedinicaPosla jedinicaPosla;

        public StartniBrojServis(IJedinicaPosla jedinicaPosla)
        {
            this.jedinicaPosla = jedinicaPosla;
        }

        // dodeljuje prijavi najmanji slobodan broj iz opsega njene kategorije
        //Ne poziva SacuvajPromene (to radi pozivalac)
        // Vraca false ako broj nije dodeljen kategorija nema opseg, opseg je pun
        public bool Dodeli(Prijava prijava)
        {
            if (prijava.StartniBroj.HasValue)
                return true;

            var kategorija = jedinicaPosla.KategorijaRepozitorijum.Vrati(prijava.KategorijaID);
            if (kategorija?.PocetniStartniBroj == null)
                return false;

            var zauzeti = jedinicaPosla.PrijavaRepozitorijum
                .VratiSve()
                .Where(p => p.KategorijaID == prijava.KategorijaID && p.StartniBroj != null)
                .Select(p => p.StartniBroj!.Value)
                .ToHashSet();

            int od = kategorija.PocetniStartniBroj.Value;
            int kraj = kategorija.PoslednjiStartniBroj!.Value;

            for (int broj = od; broj <= kraj; broj++)
            {
                if (!zauzeti.Contains(broj))
                {
                    prijava.StartniBroj = broj;
                    return true;
                }
            }

            return false;
            //metoda prolazi kroz opseg od početka i uzima prvi broj koji niko nema
            //oslobođeni broj se  ponovo koristi
        }
    }
}
