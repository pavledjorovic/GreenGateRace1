using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class Rezultat
    {
        public int RezultatID { get; set; }
        public TimeSpan Vreme { get; set; }
        public int Plasman { get; set; }
        public int? PlasmanPola { get; set; }
        public bool Zavrsio { get; set; } = true;
        public string? Napomena { get; set; }

        // Veza sa prijavom (1:1)
        public int PrijavaID { get; set; }
        public Prijava? Prijava { get; set; }

        public string VremeFormatiran =>
            Vreme.Hours > 0
                ? $"{Vreme.Hours}:{Vreme.Minutes:D2}:{Vreme.Seconds:D2}"
                : $"{Vreme.Minutes}:{Vreme.Seconds:D2}";

    }
}
