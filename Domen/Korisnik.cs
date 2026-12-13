using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class Korisnik : IdentityUser
    {
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;

        public DateTime DatumRodjenja { get; set; }
        public Pol Pol { get; set; }
        public string Zemlja { get; set; } = "Srbija";
        public string? Grad { get; set; }
        public string? Tim { get; set; } 
        public string? Slika { get; set; }
        //podaci za uplatu kotizacije, organizator
        public string? RacunPrimaoca { get; set; }   //18 cifara
        public string? NazivPrimaoca { get; set; }

        public bool ImaRacunZaUplatu =>
            !string.IsNullOrWhiteSpace(RacunPrimaoca) &&
            !string.IsNullOrWhiteSpace(NazivPrimaoca);
        public DateTime DatumRegistracije { get; set; } = DateTime.Now;

        public string ImePrezime => $"{Ime} {Prezime}";
       
    }
    public enum Pol
    {
        Muski,
        Zenski
    }
}
