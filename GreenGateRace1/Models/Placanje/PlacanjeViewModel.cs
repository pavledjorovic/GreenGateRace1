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
        //cene od danas do roka za prijavu, vise od jedne stavke znaci da se cena menja
        public List<CenaUPeriodu> Cene { get; set; } = new();
        public bool CenaSeMenja => Cene.Count > 1;
        public StatusPlacanja StatusPlacanja { get; set; }

        public string RacunPrimaoca { get; set; } = string.Empty;
        public string NazivPrimaoca { get; set; } = string.Empty;
        public string PozivNaBroj { get; set; } = string.Empty;
        public string SvrhaUplate { get; set; } = string.Empty;

        public bool JePlaceno => StatusPlacanja == StatusPlacanja.Placeno;
    }
}
