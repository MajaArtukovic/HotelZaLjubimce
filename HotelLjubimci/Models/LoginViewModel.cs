using System.ComponentModel.DataAnnotations;

namespace HotelLjubimci.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Unesite korisničko ime.")]
        [StringLength(50, ErrorMessage = "Korisničko ime može imati najviše 50 karaktera.")]
        [Display(Name = "Korisničko ime")]
        public string KorisnickoIme { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite lozinku.")]
        [StringLength(100, MinimumLength = 1,
            ErrorMessage = "Lozinka mora imati između 1 i 100 karaktera.")]
        [DataType(DataType.Password)]
        [Display(Name = "Lozinka")]
        public string Lozinka { get; set; } = string.Empty;
    }
}