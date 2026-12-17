using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace HotelLjubimci.Podaci.KlasePodataka
{
    public class Vlasnik
    {
        public int VlasnikID { get; set; }

        [Required(ErrorMessage = "Ime vlasnika je obavezno.")]
        public string Ime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prezime vlasnika je obavezno.")]
        public string Prezime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon vlasnika je obavezan.")]
        [RegularExpression(
       @"^\+?[0-9\s\-\/()]{6,20}$", ErrorMessage = "Unesite ispravan broj telefona.")]
        public string Telefon { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Unesite ispravnu e-mail adresu.")]
        public string? Email { get; set; }
        public string? Adresa { get; set; }
        public ICollection<Ljubimac> Ljubimci { get; set; } = new List<Ljubimac>();
    }
}
