
using System.ComponentModel.DataAnnotations;

namespace HotelLjubimci.Models
{
    public class KorisnikKreiranjeViewModel
    {
        [Required(ErrorMessage = "Unesite ime.")]
        [StringLength(50, ErrorMessage = "Ime može imati najviše 50 karaktera.")]
        [Display(Name = "Ime")]
        public string Ime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite prezime.")]
        [StringLength(50, ErrorMessage = "Prezime može imati najviše 50 karaktera.")]
        [Display(Name = "Prezime")]
        public string Prezime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite korisničko ime.")]
        [StringLength(50, ErrorMessage = "Korisničko ime može imati najviše 50 karaktera.")]
        [RegularExpression(
            @"^[a-zA-Z0-9._-]+$",
            ErrorMessage = "Korisničko ime može sadržati samo slova bez kvačica, brojeve, tačku, crticu i donju crtu.")]
        [Display(Name = "Korisničko ime")]
        public string KorisnickoIme { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite lozinku.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Lozinka mora imati između 8 i 100 karaktera.")]
        [DataType(DataType.Password)]
        [Display(Name = "Lozinka")]
        public string Lozinka { get; set; } = string.Empty;

        [Required(ErrorMessage = "Izaberite ulogu.")]
        [RegularExpression(
            "^(Administrator|Zaposleni)$",
            ErrorMessage = "Izabrana uloga nije dozvoljena.")]
        [Display(Name = "Uloga")]
        public string Uloga { get; set; } = "Zaposleni";
    }
}
