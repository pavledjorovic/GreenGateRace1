namespace GreenGateRace1.Servisi
{
    public static class RacunPomocnik
    {
        //proverava unos i vraca racun kao 18 cifara bez crtica, vraca false i poruku o gresci ako unos nije ispravan
        public static bool TryNormalizuj(string? unos, out string racun, out string? greska)
        {
            racun = string.Empty;
            greska = null;

            if (string.IsNullOrWhiteSpace(unos))
            {
                greska = "Unesite broj računa.";
                return false;
            }

            // dozvoljene su samo cifre i crtice 
            if (unos.Any(c => !char.IsAsciiDigit(c) && c != '-' && c != ' '))
            {
                greska = "Račun sme da sadrži samo cifre i crtice.";
                return false;
            }

            string cifre = new string(unos.Where(char.IsAsciiDigit).ToArray());
            if (cifre.Length != 18)
            {
                greska = "Račun mora imati 18 cifara (npr. 160-0000000000000-16).";
                return false;
            }

            racun = cifre;
            return true;
        }

        // 160000000000000016 ->160-0000000000000-16 za prikaz
        public static string Formatiraj(string racun) =>
            racun.Length == 18
                ? $"{racun.Substring(0, 3)}-{racun.Substring(3, 13)}-{racun.Substring(16, 2)}"
                : racun;
    }
}
