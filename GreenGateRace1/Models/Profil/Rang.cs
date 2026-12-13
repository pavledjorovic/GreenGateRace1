namespace GreenGateRace1.Models.Profil
{
    public class Rang
    {
        public string Naziv { get; set; } = string.Empty;
        public string Boja { get; set; } = string.Empty;      // hex boja
        public string Ikonica { get; set; } = string.Empty;   // emoji
        public int PotrebnoTrka { get; set; }

        // Odredjuje rang na osnovu broja zavrsenih trka
        public static Rang OdrediRang(int brojTrka)
        {
            if (brojTrka >= 100) return new Rang { Naziv = "VI", Boja = "#dc3545", Ikonica = "🔴", PotrebnoTrka = 100 };
            if (brojTrka >= 50) return new Rang { Naziv = "V", Boja = "#fd7e14", Ikonica = "🟠", PotrebnoTrka = 50 };
            if (brojTrka >= 25) return new Rang { Naziv = "IV", Boja = "#6f42c1", Ikonica = "🟣", PotrebnoTrka = 25 };
            if (brojTrka >= 10) return new Rang { Naziv = "III", Boja = "#0d6efd", Ikonica = "🔵", PotrebnoTrka = 10 };
            if (brojTrka >= 5) return new Rang { Naziv = "II", Boja = "#198754", Ikonica = "🟢", PotrebnoTrka = 5 };
            return new Rang { Naziv = "I", Boja = "#adb5bd", Ikonica = "⚪", PotrebnoTrka = 0 };
        }

        // Sledeci rang (za prikaz napretka "još X trka do sledećeg")
        public static Rang? SledeciRang(int brojTrka)
        {
            if (brojTrka < 5) return new Rang { Naziv = "II", Boja = "#198754", Ikonica = "🟢", PotrebnoTrka = 5 };
            if (brojTrka < 10) return new Rang { Naziv = "III", Boja = "#0d6efd", Ikonica = "🔵", PotrebnoTrka = 10 };
            if (brojTrka < 25) return new Rang { Naziv = "IV", Boja = "#6f42c1", Ikonica = "🟣", PotrebnoTrka = 25 };
            if (brojTrka < 50) return new Rang { Naziv = "V", Boja = "#fd7e14", Ikonica = "🟠", PotrebnoTrka = 50 };
            if (brojTrka < 100) return new Rang { Naziv = "VI", Boja = "#dc3545", Ikonica = "🔴", PotrebnoTrka = 100 };
            return null; // dostigao najviši
        }
    }
}
