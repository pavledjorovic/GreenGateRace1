using Domen;
using System.ComponentModel.DataAnnotations;

namespace GreenGateRace1.Models.Nalog
{
    public class RegistracijaViewModel
    {
        
        [Required(ErrorMessage = "Ime je obavezno")]
        [Display(Name = "Ime")]
        [StringLength(50, ErrorMessage = "Najviše 50 karaktera.")]
        public string Ime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prezime je obavezno")]
        [Display(Name = "Prezime")]
        [StringLength(50, ErrorMessage = "Najviše 50 karaktera.")]
        public string Prezime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan format emaila")]
        [Display(Name = "Email")]
        [StringLength(100, ErrorMessage = "Najviše 100 karaktera.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pol je obavezan")]
        [Display(Name = "Pol")]
        public Pol Pol { get; set; }

        [Display(Name = "Zemlja")]
        [StringLength(50, ErrorMessage = "Najviše 50 karaktera.")]
        public string Zemlja { get; set; } = "Srbija";

        [Required(ErrorMessage = "Datum rođenja je obavezan")]
        [DataType(DataType.Date)]
        [Display(Name = "Datum rođenja")]
        public DateTime DatumRodjenja { get; set; }

        [Display(Name = "Grad")]
        [StringLength(50, ErrorMessage = "Najviše 50 karaktera.")]
        public string? Grad { get; set; }

        [Display(Name = "Tim")]
        [StringLength(50, ErrorMessage = "Najviše 50 karaktera.")]
        public string? Tim { get; set; }

        [Display(Name = "Profilna slika (opciono)")]
        public IFormFile? SlikaFajl { get; set; }

        [Display(Name = "Želim da organizujem dogadjaj")]
        public bool ZeliOrganizator { get; set; }

        [StringLength(70, ErrorMessage = "Naziv može imati najviše 70 karaktera.")]
        [Display(Name = "Naziv primaoca uplate")]
        public string? NazivPrimaoca { get; set; }

        [Display(Name = "Broj računa")]
        public string? RacunPrimaoca { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [MinLength(6, ErrorMessage = "Lozinka mora imati najmanje 6 karaktera")]
        [DataType(DataType.Password)]
        [Display(Name = "Lozinka")]
        public string Lozinka { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrda lozinke je obavezna")]
        [DataType(DataType.Password)]
        [Compare("Lozinka", ErrorMessage = "Lozinke se ne podudaraju")]
        [Display(Name = "Potvrdi lozinku")]
        public string PotvrdaLozinke { get; set; } = string.Empty;
    }
}
