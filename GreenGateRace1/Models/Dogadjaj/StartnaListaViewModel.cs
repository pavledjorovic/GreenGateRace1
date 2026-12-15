using Domen;

namespace GreenGateRace1.Models.Dogadjaj
{
    public class StartnaListaViewModel
    {
        public int DogadjajID { get; set; }
        public string NazivDogadjaja { get; set; } = string.Empty;
        public DateTime DatumOdrzavanja { get; set; }
        public string Lokacija { get; set; } = string.Empty;
        public List<UcesnikViewModel> Ucesnici { get; set; } = new();

        public int UkupnoPrijavljenih => Ucesnici.Count;
        public int UkupnoPlacenih => Ucesnici.Count(u => u.JePlaceno);
        public bool BrojeviKonacni { get; set; }
        public bool MozeUpravljati { get; set; }
    }

    public class UcesnikViewModel
    {
        public int RedniBroj { get; set; }
        public int? StartniBroj { get; set; }
        public string ImePrezime { get; set; } = string.Empty;
        public Pol Pol { get; set; }
        public string? Tim { get; set; }
        public string? Grad { get; set; }
        public string Zemlja { get; set; } = string.Empty;
        public string Kategorija { get; set; } = string.Empty;
        public bool JePlaceno { get; set; }
        public int PrijavaID { get; set; }
        public DateTime DatumPrijave { get; set; }
    }
}