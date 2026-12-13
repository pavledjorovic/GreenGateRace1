using System.ComponentModel.DataAnnotations;

namespace GreenGateRace1.Models.Organizatori
{
    public class RacunOrganizatoraViewModel
    {
        public string KorisnikID { get; set; } = string.Empty;
        public string ImePrezime { get; set; } = string.Empty;//samo za prikaz

        [Required(ErrorMessage = "Unesite naziv primaoca.")]
        [StringLength(70, ErrorMessage = "Naziv može imati najviše 70 karaktera.")]
        [Display(Name = "Naziv primaoca uplate")]
        public string NazivPrimaoca { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite broj računa.")]
        [Display(Name = "Broj računa")]
        public string RacunPrimaoca { get; set; } = string.Empty;
    }
}
