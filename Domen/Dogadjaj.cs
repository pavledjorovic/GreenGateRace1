using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class Dogadjaj
    {
        public int DogadjajID { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;
        public DateTime DatumOdrzavanja { get; set; }
        public DateTime RokPrijave { get; set; }
        public string Lokacija { get; set; } = string.Empty;
        public string? Slika { get; set; }
        public TipTrke TipTrke { get; set; }
        public StatusDogadjaja Status { get; set; } = StatusDogadjaja.Nadolazeci;
        //false dok traju prijave  brojevi su privremeni a true kad se brojevi konacno odrede
        public bool BrojeviKonacni { get; set; }
        public DateTime DatumKreiranja { get; set; } = DateTime.Now;
        // Organizator (vezan za Korisnika sa ulogom Organizator)
        public string OrganizatorID { get; set; } = string.Empty;
        public Korisnik? Organizator { get; set; }
        // Kategorije koje pripadaju ovom dogadjaju
        public ICollection<Kategorija> Kategorije { get; set; } = new List<Kategorija>();
        //izracnato svojstvo
        public bool PrijaveSuOtvorene =>
             Status != StatusDogadjaja.Otkazan &&
             Status != StatusDogadjaja.Zavrsen &&
             DateTime.Now < RokPrijave.Date.AddDays(1);
    }

    public enum TipTrke
    {
        Trail,
        Ulicna,
        OCR,
        Maraton,
        Polumaraton,
        Ostalo
    }
    public enum StatusDogadjaja
    {
        Nadolazeci,
        PrijaveOtvorene,
        PrijaveZatvorene,
        Zavrsen,
        Otkazan
    }

}

