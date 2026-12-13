using Domen;

namespace GreenGateRace1.Models.Placanje
{

    public class PlacanjeViewModel
    {
        public int PrijavaID { get; set; }
        public string NazivDogadjaja { get; set; } = string.Empty;
        public string NazivKategorije { get; set; } = string.Empty;
        public string ImePrezimeTrkaca { get; set; } = string.Empty;
        public decimal Iznos { get; set; }
        public DateTime RokPrijave { get; set; }
        public StatusPlacanja StatusPlacanja { get; set; }

        public string RacunPrimaoca { get; set; } = string.Empty;
        public string NazivPrimaoca { get; set; } = string.Empty;
        public string PozivNaBroj { get; set; } = string.Empty;
        public string SvrhaUplate { get; set; } = string.Empty;

        public bool JePlaceno => StatusPlacanja == StatusPlacanja.Placeno;
    }
}
