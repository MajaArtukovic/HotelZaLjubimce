
namespace HotelLjubimci.Podaci.KlasePodataka
{
    public class StavkaUgovora
    {
        public int StavkaUgovoraID { get; set; }
        public int UgovorID { get; set; }
        public int UslugaID { get; set; }
        public string NazivUsluge { get; set; } = string.Empty;
        public int Kolicina { get; set; }
        public decimal JedinicnaCena { get; set; }
        public decimal IznosStavke { get; set; }
        public Ugovor? Ugovor { get; set; }
        public Usluga? Usluga { get; set; }
    }
}
