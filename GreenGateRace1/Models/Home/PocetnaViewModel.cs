using Domen;

namespace GreenGateRace1.Models.Home
{
    public class PocetnaViewModel
    {
        public List<Domen.Dogadjaj> NadolazeceTrke { get; set; } = new();
        public List<ProsleTrkeViewModel> ProsleTrke { get; set; } = new();
        public bool ImaAktivanZahtev { get; set; }
    }

    public class ProsleTrkeViewModel
    {
        public int DogadjajID { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public DateTime Datum { get; set; }
        public string Lokacija { get; set; } = string.Empty;
        public List<PobednikKategorije> Pobednici { get; set; } = new();
    }

    public class PobednikKategorije
    {
        public string NazivKategorije { get; set; } = string.Empty;
        public string? ImePobednika { get; set; }
        public string? Vreme { get; set; }
    }
}
