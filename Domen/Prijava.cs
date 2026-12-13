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
        public decimal IznosKotizacije { get; set; } //cena u trenutku prijave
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
        //primalac uplate zamrznut u trenutku prijave(kao IznosKotizacije),
        //da kasnija promena racuna organizatora ne menja uplatu za postojecu prijavu
        public string? NazivPrimaoca { get; set; }
        public string? RacunPrimaoca { get; set; }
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