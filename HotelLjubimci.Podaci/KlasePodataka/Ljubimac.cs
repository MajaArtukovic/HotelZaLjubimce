    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;

    namespace HotelLjubimci.Podaci.KlasePodataka
    {
        public class Ljubimac
        {
            public int LjubimacID { get; set; }
            public int VlasnikID { get; set; }

            [Required(ErrorMessage = "Ime ljubimca je obavezno.")]
            public string Ime { get; set; } = string.Empty;

            [Required(ErrorMessage = "Vrsta ljubimca je obavezna.")]
            public string Vrsta { get; set; } = string.Empty;
            public string? Rasa { get; set; }
            public string? Pol { get; set; }

            [Range(0, 600, ErrorMessage = "Starost mora biti između 0 i 600 meseci.")]
            public int? StarostUMesecima { get; set; }
            public string? Napomena { get; set; }
            public Vlasnik? Vlasnik { get; set; }
            public ICollection<Ugovor> Ugovori { get; set; } = new List<Ugovor>();
        }
    }
