using System.Collections.Generic;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Models
{
    public class UgovorDetaljiViewModel
    {
        public Ugovor Ugovor { get; set; } = new();

        public Ljubimac Ljubimac { get; set; } = new();

        public Vlasnik Vlasnik { get; set; } = new();

        public TipSmestaja TipSmestaja { get; set; } = new();

        public Korisnik Korisnik { get; set; } = new();

        public List<StavkaUgovora> Stavke { get; set; } = new();
    }
}