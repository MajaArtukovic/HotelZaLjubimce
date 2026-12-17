using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace HotelLjubimci.Podaci.KlasePodataka
{
    public class Ugovor
    {
        public int UgovorID { get; set; }

        [Required(ErrorMessage = "Izaberite ljubimca.")]
        [Range(1, int.MaxValue, ErrorMessage = "Izaberite ljubimca.")]
        [Display(Name = "Ljubimac")]
        public int LjubimacID { get; set; }

        [Required(ErrorMessage = "Izaberite tip smeštaja.")]
        [Range(1, int.MaxValue, ErrorMessage = "Izaberite tip smeštaja.")]
        [Display(Name = "Tip smeštaja")]
        public int TipSmestajaID { get; set; }

        [Required(ErrorMessage = "Izaberite zaposlenog.")]
        [Range(1, int.MaxValue, ErrorMessage = "Izaberite zaposlenog.")]
        [Display(Name = "Zaposleni")]
        public int KorisnikID { get; set; }

        public DateTime DatumPrijema { get; set; }
        public DateTime DatumPreuzimanja { get; set; }

        public int BrojDana { get; set; }
        public decimal CenaPoDanu { get; set; }
        public decimal CenaSmestaja { get; set; }
        public decimal UkupnoDodatneUsluge { get; set; }
        public decimal UkupanIznos { get; set; }
        public decimal PopustProcenat { get; set; }
        public decimal IznosPopusta { get; set; }
        public decimal IznosZaPlacanje { get; set; }
        public Ljubimac? Ljubimac { get; set; }

        public TipSmestaja? TipSmestaja { get; set; }

        public Korisnik? Korisnik { get; set; }

        public ICollection<StavkaUgovora> StavkeUgovora { get; set; } = new List<StavkaUgovora>();
    }
}
