using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class Prijava
    {
        public int PrijavaID { get; set; }
        public DateTime DatumPrijave { get; set; } = DateTime.Now;
        public StatusPrijave Status { get; set; } = StatusPrijave.Podneta;
        //cena u trenutku prijave, a pri potvrdi uplate se upisuje cena koja je vazila na dan uplate
        //za neplacenu prijavu trenutni dug daje IznosNaDan
        public decimal IznosKotizacije { get; set; }
        public int? StartniBroj { get; set; } //pre trke
        public string? Napomena { get; set; }

        public string TrkacID { get; set; } = string.Empty;
        public Korisnik? Trkac { get; set; }

        public int KategorijaID { get; set; }
        public Kategorija? Kategorija { get; set; }

        public StatusPlacanja StatusPlacanja { get; set; } = StatusPlacanja.Nije;
        public DateTime? DatumPlacanja { get; set; }
        public string? ReferenceTransakcije { get; set; }
         
        //popunjava se posle trke
        public Rezultat? Rezultat { get; set; }
        //da trkac ne dobije 2 ista mejla za poskupljenje prijava upisemo podsetnik
        public int? PoslednjiPodsetnikPeriodID { get; set; }
        //primalac uplate zamrznut u trenutku prijave,
        //da kasnija promena racuna organizatora ne menja uplatu za postojecu prijavu
        public string? NazivPrimaoca { get; set; }
        public string? RacunPrimaoca { get; set; }

        //koliko trkac placa ako uplati datog dana: cena zavisi od datuma uplate, ne od datuma prijave
        //placenoj prijavi se iznos vise ne menja, a posle isteka roka ostaje cena poslednjeg dana roka
        //Kategorija (sa CenovniPeriodi) i Dogadjaj moraju biti ucitani
        public decimal IznosNaDan(DateTime dan)
        {
            if (StatusPlacanja == StatusPlacanja.Placeno || StatusPlacanja == StatusPlacanja.Vraceno ||
                Kategorija?.Dogadjaj == null)
                return IznosKotizacije;

            DateTime rok = Kategorija.Dogadjaj.RokPrijave;
            return Kategorija.CenaNaDan(dan.Date > rok.Date ? rok : dan);
        }

        //cene koje cekaju trkaca od danas do roka za prijavu (prazno ako je placeno ili je rok istekao)
        public List<CenaUPeriodu> PreostaleCene()
        {
            if (StatusPlacanja == StatusPlacanja.Placeno || StatusPlacanja == StatusPlacanja.Vraceno ||
                Kategorija?.Dogadjaj == null)
                return new List<CenaUPeriodu>();

            return Kategorija.RasporedCena(DateTime.Today, Kategorija.Dogadjaj.RokPrijave);
        }
    }

    public enum StatusPrijave
    {
        Podneta,   //prijavljen, ali ceka potvrdu placanja
        Potvrdjena,
        Otkazana,
        NaCekanju //nema mesta, na cekanju
    }

    public enum StatusPlacanja
    {
        Nije,
        NaCekanju,
        Placeno,
        Vraceno //refundacija
    }
}