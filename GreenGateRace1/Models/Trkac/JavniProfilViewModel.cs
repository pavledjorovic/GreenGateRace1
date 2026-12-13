using GreenGateRace1.Models.Profil;

namespace GreenGateRace1.Models.Trkac
{
    public class JavniProfilViewModel
    {
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string? Grad { get; set; }
        public string? Tim { get; set; }
        public string? Slika { get; set; }
        public Rang Rang { get; set; } = new();
        public List<JavnaTrka> Istorija { get; set; } = new();

        public string ImePrezime => $"{Ime} {Prezime}";
    }

    public class JavnaTrka
    {
        public string NazivDogadjaja { get; set; } = string.Empty;
        public int DogadjajID { get; set; }
        public string NazivKategorije { get; set; } = string.Empty;
        public DateTime DatumTrke { get; set; }
        public string? VremeFormatiran { get; set; }
        public int? Plasman { get; set; }
    }
}
