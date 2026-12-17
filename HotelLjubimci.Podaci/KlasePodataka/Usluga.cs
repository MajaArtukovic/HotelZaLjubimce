using System.Collections.Generic;

namespace HotelLjubimci.Podaci.KlasePodataka
{
    public class Usluga
    {
        public int UslugaID { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string? Opis { get; set; }
        public decimal Cena { get; set; }
        public ICollection<StavkaUgovora> StavkeUgovora { get; set; } = new List<StavkaUgovora>();
    }
}
