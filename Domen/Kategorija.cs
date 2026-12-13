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
        //ako postoji aktivan cenovni period, koristi njegovu cenu.
        //ako ne postoji (npr organizator nije definisao periode), koristi osnovnu Kotizacija
        public decimal TrenutnaKotizacija
        {
            get
            {
                var aktivanPeriod = CenovniPeriodi?
                    .FirstOrDefault(cp => cp.JeAktivan);

                return aktivanPeriod?.Cena ?? Kotizacija;
            }
        }
    }
}
