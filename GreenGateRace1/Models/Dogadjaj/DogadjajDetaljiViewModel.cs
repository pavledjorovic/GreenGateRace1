using Domen;

namespace GreenGateRace1.Models.Dogadjaj
{
    public class DogadjajDetaljiViewModel
    {
        public int DogadjajID { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;
        public DateTime DatumOdrzavanja { get; set; }
        public DateTime RokPrijave { get; set; }
        public string Lokacija { get; set; } = string.Empty;
        public TipTrke TipTrke { get; set; }
        public StatusDogadjaja Status { get; set; }
        public string OrganizatorImePrezime { get; set; } = string.Empty;
        public List<Kategorija> Kategorije { get; set; } = new();
        public bool KorisnikJeOrganizator { get; set; }
        public bool MozeUpravljati { get; set; }
        public string? Slika { get; set; }
        public bool PrijaveSuOtvorene { get; set; }
    }
}
