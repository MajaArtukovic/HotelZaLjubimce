using System.Collections.Generic;

namespace HotelLjubimci.Podaci.KlasePodataka
{
    public class Korisnik
    {
        public int KorisnikID { get; set; }
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string KorisnickoIme { get; set; } = string.Empty;
        public string Lozinka { get; set; } = string.Empty;
        public string Uloga { get; set; } = string.Empty;

        // Jedan korisnik može evidentirati više ugovora
        public ICollection<Ugovor> Ugovori { get; set; }
            = new List<Ugovor>();
    }
}
