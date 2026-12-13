using Domen;

namespace GreenGateRace1.Models.Prijava
{
    public class MojaPrijavaViewModel
    {
        public int PrijavaID { get; set; }
        public string NazivDogadjaja { get; set; } = string.Empty;
        public string NazivKategorije { get; set; } = string.Empty;
        public double Distanca { get; set; }
        public string Lokacija { get; set; } = string.Empty;
        public DateTime DatumTrke { get; set; }
        public DateTime DatumPrijave { get; set; }
        public decimal IznosKotizacije { get; set; }
        public StatusPrijave Status { get; set; }
        public StatusPlacanja StatusPlacanja { get; set; }
        public int? StartniBroj { get; set; }

        // Rezultat ako postoji
        public string? VremeFormatiran { get; set; }
        public int? Plasman { get; set; }
        public bool BrojeviKonacni { get; set; }
        public int DogadjajID { get; set; }
    }
}
