using GreenGateRace1.Models.Prijava;

namespace GreenGateRace1.Models.Profil
{
    public class ProfilViewModel
    {
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Grad { get; set; }
        public string? Tim { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public DateTime DatumRegistracije { get; set; }
        public string? Slika { get; set; }
        public bool ImaAktivanZahtev { get; set; }

        //statistike
        public int UkupnoTrka { get; set; }
        public int NadolazeceTrke { get; set; }
        public double UkupnoKilometara { get; set; }

        //istorija prijava
        public List<MojaPrijavaViewModel> Prijave { get; set; } = new();
        //lista bedzeva
        public List<Bedz> Bedzevi { get; set; } = new();
        //za profil trkaca
        public Rang Rang { get; set; } = new();
        public Rang? SledeciRang { get; set; }
        //poredenje iste trke po godinama
        public List<Models.Profil.PoredjenjeTrke> Poredjenja { get; set; } = new();

        public string ImePrezime => $"{Ime} {Prezime}";
        public int Godine => DateTime.Now.Year - DatumRodjenja.Year;
    }
}
