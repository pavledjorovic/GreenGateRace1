using Domen;

namespace GreenGateRace1.Models.CenovniPeriodi
{
    public class UpravljajPeriodimaViewModel
    {
        public int KategorijaID { get; set; }
        public int DogadjajID { get; set; }
        public string NazivKategorije { get; set; } = string.Empty;
        public string NazivDogadjaja { get; set; } = string.Empty;
        public decimal OsnovnaKotizacija { get; set; }
        public List<CenovniPeriod> Periodi { get; set; } = new();
    }
}
