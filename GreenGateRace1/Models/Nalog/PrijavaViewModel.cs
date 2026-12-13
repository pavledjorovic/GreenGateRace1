using System.ComponentModel.DataAnnotations;

namespace GreenGateRace1.Models.Nalog
{
    public class PrijavaViewModel
    {
        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan format emaila")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [DataType(DataType.Password)]
        [Display(Name = "Lozinka")]
        public string Lozinka { get; set; } = string.Empty;

        [Display(Name = "Zapamti me")]
        public bool ZapamtiMe { get; set; }
        public string? ReturnUrl { get; set; }
    }
}
