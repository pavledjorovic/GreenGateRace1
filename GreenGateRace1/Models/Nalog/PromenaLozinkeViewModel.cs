using System.ComponentModel.DataAnnotations;

namespace GreenGateRace1.Models.Nalog
{
    public class PromenaLozinkeViewModel
    {
        [Required(ErrorMessage = "Unesite trenutnu lozinku")]
        [DataType(DataType.Password)]
        [Display(Name = "Trenutna lozinka")]
        public string TrenutnaLozinka { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite novu lozinku")]
        [MinLength(6, ErrorMessage = "Lozinka mora imati najmanje 6 karaktera")]
        [DataType(DataType.Password)]
        [Display(Name = "Nova lozinka")]
        public string NovaLozinka { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrda lozinke je obavezna")]
        [DataType(DataType.Password)]
        [Compare("NovaLozinka", ErrorMessage = "Lozinke se ne podudaraju")]
        [Display(Name = "Potvrdi novu lozinku")]
        public string PotvrdaLozinke { get; set; } = string.Empty;
    }
}
