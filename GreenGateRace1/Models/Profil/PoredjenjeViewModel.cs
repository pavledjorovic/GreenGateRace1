namespace GreenGateRace1.Models.Profil
{
    public class PoredjenjeTrke
    {
        public string NazivTrke { get; set; } = string.Empty;
        public double Distanca { get; set; }
        public List<IzdanjeTrke> Izdanja { get; set; } = new();
    }
    public class IzdanjeTrke
    {
        public int Godina { get; set; }
        public DateTime Datum { get; set; }
        public string VremeFormatiran { get; set; } = string.Empty;
        public TimeSpan Vreme { get; set; }
        public int Plasman { get; set; }
        public int? PlasmanPola { get; set; }

        // Razlika u odnosu na prethodno izdanje
        public TimeSpan? RazlikaVreme { get; set; }//ipak cu samo plasman uporediti
        public int? RazlikaPlasman { get; set; }
    }
}
