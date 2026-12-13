using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class ZahtevOrganizatora
    {
        public int ZahtevOrganizatoraID { get; set; }
        public string KorisnikID { get; set; } = string.Empty;
        public Korisnik? Korisnik { get; set; }
        public DateTime DatumZahteva { get; set; } = DateTime.Now;
        public StatusZahteva Status { get; set; } = StatusZahteva.NaCekanju;
        public DateTime? DatumOdgovora { get; set; }
        //pdaci za uplatu koje organizator navodi u zahtevu
        public string? NazivPrimaoca { get; set; }
        public string? RacunPrimaoca { get; set; }
    }
    public enum StatusZahteva
    {
        NaCekanju,
        Odobren,
        Odbijen
    }
}
