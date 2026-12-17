using System.Collections.Generic;

namespace HotelLjubimci.Podaci.KlasePodataka
{
    public class TipSmestaja
    {
        public int TipSmestajaID { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string? Opis { get; set; }
        public decimal CenaPoDanu { get; set; }
        public ICollection<Ugovor> Ugovori { get; set; } = new List<Ugovor>();
    }
}
