using System.ComponentModel.DataAnnotations;

namespace GreenGateRace1.Models.Kategorije
{
    public class KreirajKategorijuViewModel
    {
        public int DogadjajID { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan")]
        [Display(Name = "Naziv kategorije")]
        [StringLength(100, ErrorMessage = "Najviše 100 karaktera.")]
        public string Naziv { get; set; } = string.Empty;

        [Required(ErrorMessage = "Distanca je obavezna")]
        [Display(Name = "Distanca (km)")]
        [Range(0.1, 1000, ErrorMessage = "Distanca mora biti između 0.1 i 1000 km")]
        public double Distanca { get; set; }

        [Required(ErrorMessage = "Kotizacija je obavezna")]
        [Display(Name = "Kotizacija (din)")]
        [Range(0, 100000, ErrorMessage = "Kotizacija ne može biti negativna (0 znači besplatno).")]
        public decimal Kotizacija { get; set; }

        [Required(ErrorMessage = "Maksimalan broj učesnika je obavezan")]
        [Display(Name = "Maks. broj učesnika")]
        [Range(1, 10000, ErrorMessage = "Mora biti između 1 i 10000")]
        public int MaksUcesnika { get; set; }

        [Required(ErrorMessage = "Početni startni broj je obavezan")]
        [Display(Name = "Početni startni broj")]
        [Range(1, 100000, ErrorMessage = "Mora biti između 1 i 100000")]
        public int? PocetniStartniBroj { get; set; }

        [Display(Name = "Opis")]
        [StringLength(1000, ErrorMessage = "Najviše 1000 karaktera.")]
        public string? Opis { get; set; }

    }
}
