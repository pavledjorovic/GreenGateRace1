using Domen;

namespace GreenGateRace1.Models.Dashboard
{
    public class DashboardViewModel
    {
        public List<DashboardRed> Redovi { get; set; } = new();

        public int UkupnoDogadjaja => Redovi.Count;
        public int UkupnoPrijavljenih => Redovi.Sum(r => r.BrojPrijavljenih);
        public decimal UkupanPrihod => Redovi.Sum(r => r.Prihod);
    }

    public class DashboardRed
    {
        public int DogadjajID { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public DateTime DatumOdrzavanja { get; set; }
        public StatusDogadjaja Status { get; set; }
        public int BrojKategorija { get; set; }
        public int BrojPrijavljenih { get; set; }
        public int BrojPlacenih { get; set; }
        public decimal Prihod { get; set; }
        public bool BrojeviKonacni { get; set; }

        public bool JeProsla => DatumOdrzavanja < DateTime.Now;
    }
}
