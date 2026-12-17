using System;
using System.Collections.Generic;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Models
{
    public class UgovorListaViewModel
    {
        public List<Ugovor> Ugovori { get; set; } = new();

        public Dictionary<int, string> ImenaLjubimaca { get; set; } = new();

        public DateTime? DatumOd { get; set; }

        public DateTime? DatumDo { get; set; }
    }
}