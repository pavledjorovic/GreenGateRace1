namespace GreenGateRace1.Servisi
{
    public class FajlServis
    {
        private readonly IWebHostEnvironment environment;
        private readonly string[] dozvoljeneEkstenzije = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxVelicinaBajtova = 5 * 1024 * 1024; //5MB

        public FajlServis(IWebHostEnvironment environment)
        {
            this.environment = environment;
        }

        //vraca poruku o gresci ili null ako je slika u redu (ili je nema, slika je opciona)
        // kontroleri je pozivaju pre cuvanja, pa korisnik dobija poruku umesto greske 
        public string? Proveri(IFormFile? fajl)
        {
            if (fajl == null || fajl.Length == 0)
                return null;

            string ekstenzija = Path.GetExtension(fajl.FileName).ToLowerInvariant();
            if (!dozvoljeneEkstenzije.Contains(ekstenzija))
                return "Dozvoljeni formati slike su JPG, PNG i WEBP.";

            if (fajl.Length > MaxVelicinaBajtova)
                return "Slika ne sme biti veća od 5 MB.";

            if (!SadrzajJeSlika(fajl))
                return "Izabrani fajl nije ispravna slika.";

            return null;
        }

        // podfolder npr "dogadjaji" ili "korisnici"
        public async Task<string?> SacuvajSlikuAsync(IFormFile? fajl, string podfolder)
        {
            if (fajl == null || fajl.Length == 0)
                return null;

            //sigurnosna mreza: kontroleri bi trebalo da su vec pozvali Proveri
            string? greska = Proveri(fajl);
            if (greska != null)
                throw new InvalidOperationException(greska);

            string ekstenzija = Path.GetExtension(fajl.FileName).ToLowerInvariant();
            string nazivFajla = $"{Guid.NewGuid()}{ekstenzija}";
            string putanjaFoldera = Path.Combine(environment.WebRootPath, "images", podfolder);
            Directory.CreateDirectory(putanjaFoldera);

            string punaPutanja = Path.Combine(putanjaFoldera, nazivFajla);
            using (var stream = new FileStream(punaPutanja, FileMode.Create))
            {
                await fajl.CopyToAsync(stream);
            }

            return $"/images/{podfolder}/{nazivFajla}";
        }

        public void ObrisiSliku(string? relativnaPutanja)
        {
            if (string.IsNullOrWhiteSpace(relativnaPutanja)) return;
            //demo slike su deo repozitorijuma i dele ih demo dogadjaji, ne brisu se
            if (relativnaPutanja.StartsWith("/images/demo/", StringComparison.OrdinalIgnoreCase)) return;
            string punaPutanja = Path.Combine(environment.WebRootPath, relativnaPutanja.TrimStart('/'));
            if (File.Exists(punaPutanja))
                File.Delete(punaPutanja);
        }

        //proverava prvih bajtova fajla ("magic bytes"), a ne samo ekstenziju:
        // JPEG pocinje sa FF D8 FF, PNG sa 89 50 4E 47, WEBP sa "RIFF....WEBP"
        private static bool SadrzajJeSlika(IFormFile fajl)
        {
            var z = new byte[12];
            using var stream = fajl.OpenReadStream();
            int procitano = stream.ReadAtLeast(z, z.Length, throwOnEndOfStream: false);
            if (procitano < 12) return false;

            bool jpg = z[0] == 0xFF && z[1] == 0xD8 && z[2] == 0xFF;
            bool png = z[0] == 0x89 && z[1] == 0x50 && z[2] == 0x4E && z[3] == 0x47;
            bool webp = z[0] == 'R' && z[1] == 'I' && z[2] == 'F' && z[3] == 'F' &&
                        z[8] == 'W' && z[9] == 'E' && z[10] == 'B' && z[11] == 'P';

            return jpg || png || webp;
        }
    }
}