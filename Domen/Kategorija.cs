using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class Kategorija
    {
        public int KategorijaID { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public double Distanca { get; set; }
        public decimal Kotizacija { get; set; }
        public int MaksUcesnika { get; set; }
        public string? Opis { get; set; }
        //prvi startni broj ove kategorije, opseg ide do PocetniStartniBroj + MaksUcesnika - 1
        public int? PocetniStartniBroj { get; set; }
        public int DogadjajID { get; set; }
        public Dogadjaj? Dogadjaj { get; set; }

        public ICollection<Prijava> Prijave { get; set; } = new List<Prijava>();
        public ICollection<CenovniPeriod> CenovniPeriodi { get; set; } = new List<CenovniPeriod>();

        public int BrojPrijavljenih =>
            Prijave?.Count(p => p.Status != StatusPrijave.Otkazana &&
                                p.Status != StatusPrijave.NaCekanju) ?? 0;

        public bool ImaMesta => BrojPrijavljenih < MaksUcesnika;
        public int? PoslednjiStartniBroj =>
            PocetniStartniBroj.HasValue ? PocetniStartniBroj + MaksUcesnika - 1 : null;
        public decimal TrenutnaKotizacija => CenaNaDan(DateTime.Today);

        //ako za taj dan postoji cenovni period, koristi njegovu cenu.
        //ako ne postoji (npr organizator nije definisao periode), koristi osnovnu Kotizacija
        //CenovniPeriodi moraju biti ucitani (Include), inace se uvek vraca osnovna cena
        public decimal CenaNaDan(DateTime dan)
        {
            var period = CenovniPeriodi?
                .FirstOrDefault(cp => dan.Date >= cp.DatumOd.Date && dan.Date <= cp.DatumDo.Date);

            return period?.Cena ?? Kotizacija;
        }

        //cene od jednog do drugog dana (ukljucujuci oba), uzastopni dani sa istom cenom su spojeni
        //ide dan po dan, pa su pokriveni i razmaci izmedju perioda u kojima vazi osnovna cena
        public List<CenaUPeriodu> RasporedCena(DateTime odDana, DateTime doDana)
        {
            var raspored = new List<CenaUPeriodu>();

            for (var dan = odDana.Date; dan <= doDana.Date; dan = dan.AddDays(1))
            {
                decimal cena = CenaNaDan(dan);

                if (raspored.Count > 0 && raspored[^1].Cena == cena)
                    raspored[^1] = raspored[^1] with { Do = dan };
                else
                    raspored.Add(new CenaUPeriodu(dan, dan, cena));
            }

            return raspored;
        }
    }

    //cena koja vazi od jednog do drugog dana, ukljucujuci oba
    public record CenaUPeriodu(DateTime Od, DateTime Do, decimal Cena);
}
