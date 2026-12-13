using Domen;

namespace GreenGateRace1.Models.Dogadjaj
{
    public class TrkaStavka
    {
        public int DogadjajID { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public DateTime Datum { get; set; }
        public string Lokacija { get; set; } = string.Empty;
        public TipTrke Tip { get; set; }
        public string? Slika { get; set; }
        public bool PrijaveSuOtvorene { get; set; }
        public bool ImaRezultate { get; set; }
        public DateTime RokPrijave { get; set; }
    }
    public class MesecGrupa
    {
        public string Naslov { get; set; } = string.Empty;
        public List<TrkaStavka> Trke { get; set; } = new();
    }
    public class GodinaGrupa
    {
        public int Godina { get; set; }
        public List<TrkaStavka> Trke { get; set; } = new();
    }
    public class TrkeViewModel
    {
        public string Tab { get; set; } = "nadolazece";
        public TipTrke? Tip { get; set; }               //filter nadolazecih
        public int? Godina { get; set; }                //filter proslih
        public List<MesecGrupa> Nadolazece { get; set; } = new();
        public List<GodinaGrupa> Prosle { get; set; } = new();
        public List<int> DostupneGodine { get; set; } = new();
    }
}
