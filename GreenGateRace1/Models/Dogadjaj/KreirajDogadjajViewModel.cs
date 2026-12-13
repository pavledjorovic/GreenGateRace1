using Domen;
using GreenGateRace1.Models.Kategorije;
using System.ComponentModel.DataAnnotations;

namespace GreenGateRace1.Models.Dogadjaj
{
    public class KreirajDogadjajViewModel
    {
        [Required(ErrorMessage = "Naziv je obavezan")]
        [Display(Name = "Naziv")]
        [StringLength(100, ErrorMessage = "Najviše 100 karaktera.")]
        public string Naziv { get; set; } = string.Empty;

        [Required(ErrorMessage = "Opis je obavezan")]
        [Display(Name = "Opis")]
        [StringLength(4000, ErrorMessage = "Najviše 4000 karaktera.")]
        public string Opis { get; set; } = string.Empty;

        [Required(ErrorMessage = "Datum održavanja je obavezan")]
        [DataType(DataType.Date)]
        [Display(Name = "Datum održavanja")]
        public DateTime DatumOdrzavanja { get; set; }

        [Required(ErrorMessage = "Rok prijave je obavezan")]
        [DataType(DataType.Date)]
        [Display(Name = "Rok prijave")]
        public DateTime RokPrijave { get; set; }

        [Required(ErrorMessage = "Lokacija je obavezna")]
        [Display(Name = "Lokacija")]
        [StringLength(100, ErrorMessage = "Najviše 100 karaktera.")]
        public string Lokacija { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tip trke je obavezan")]
        [Display(Name = "Tip trke")]
        public TipTrke? TipTrke { get; set; }

        [Display(Name = "Slika događaja")]
        public IFormFile? SlikaFajl { get; set; }
        public string? TrenutnaSlika { get; set; }
        //Samo pri kreiranju prva kategorija koja se pravi zajedno sa dogadjajem
        //bez inicijalizacije, da je Izmeni koji deli ovaj ViewModel ne validira
        public KreirajKategorijuViewModel? PrvaKategorija { get; set; }
    }
}
