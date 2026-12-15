using Domen;
using QRCoder;

namespace GreenGateRace1.Servisi
{
    public class QrKodServis
    {
        //mali nepromenljivi tip  dva podatka koja uvek idu zajedno
        public record Primalac(string RacunPrimaoca, string NazivPrimaoca);

        //primalac uplate: prvo iz same prijave (zamrznuto), a za stare prijave
        // rezerva je trenutni racun organizatora Vraca null ako racuna nema nigde 
        public static Primalac? VratiPrimaoca(Prijava prijava)
        {
            if (!string.IsNullOrWhiteSpace(prijava.RacunPrimaoca) &&
                !string.IsNullOrWhiteSpace(prijava.NazivPrimaoca))
                return new Primalac(prijava.RacunPrimaoca, prijava.NazivPrimaoca);

            var organizator = prijava.Kategorija?.Dogadjaj?.Organizator;
            if (organizator != null && organizator.ImaRacunZaUplatu)
                return new Primalac(organizator.RacunPrimaoca!, organizator.NazivPrimaoca!);

            return null;
        }
        //vraca organizatora kao primaoca uplate ili null ako nije uneo racun
       /* public static Korisnik? VratiPrimaoca(Prijava prijava)
        {
            var organizator = prijava.Kategorija?.Dogadjaj?.Organizator;
            return organizator != null && organizator.ImaRacunZaUplatu ? organizator : null;
        }*/
        public byte[] GenerisiQrKod(Prijava prijava)
        {
            string ipsString = GenerisiIpsString(prijava);

            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(ipsString, QRCodeGenerator.ECCLevel.M);
            var qrCode = new PngByteQRCode(qrData);
            return qrCode.GetGraphic(10);
        }
        // Vrednost u IPS stringu ne sme da sadrzi "|" (to je separator polja) ni kontrolne znake
        // (novi red i slicno), i ima ogranicenu duzinu po specifikaciji
        private static string Ocisti(string? tekst, int maxDuzina)
        {
            if (string.IsNullOrWhiteSpace(tekst)) return string.Empty;

            string cist = new string(tekst.Where(c => c != '|' && !char.IsControl(c)).ToArray()).Trim();

            return cist.Length > maxDuzina
                ? cist.Substring(0, maxDuzina).TrimEnd()
                : cist;
        }
        //NBS IPS QR string po zvanicnoj specifikaciji
        public string GenerisiIpsString(Prijava prijava)
        {
            // Iznos:format RSD1234,56 (zarez kao decimalni separator), po ceni koja vazi danas
            string iznos = "RSD" + prijava.IznosNaDan(DateTime.Today).ToString("0.00").Replace(".", ",");
            // Svrha max 35 karaktera po specifikaciji
            string svrha = Ocisti($"Kotizacija {prijava.Kategorija?.Dogadjaj?.Naziv}", 35);
            var primalac = VratiPrimaoca(prijava)
             ?? throw new InvalidOperationException("Organizator nije uneo račun za uplatu.");

            return $"K:PR|V:01|C:1" +
                   $"|R:{primalac.RacunPrimaoca}" +
                   $"|N:{Ocisti(primalac.NazivPrimaoca, 70)}" +
                   $"|I:{iznos}" +
                   $"|SF:189" +
                   $"|S:{svrha}" +
                   $"|RO:00{prijava.PrijavaID:D6}";
            //Objašnjenje IPS stringa: K:PR (nalog za prenos), V:01 (verzija), C:1 (UTF-8),
            //R: račun primaoca (18 cifara), N: naziv primaoca, I: iznos sa RSD prefiksom i zarezom,
            //SF:189 šifra plaćanja, S: svrha, RO: poziv na broj (model 00 + broj prijave).
            //ECC nivo mora biti M i zato ECCLevel.M.
        }
    }
}
