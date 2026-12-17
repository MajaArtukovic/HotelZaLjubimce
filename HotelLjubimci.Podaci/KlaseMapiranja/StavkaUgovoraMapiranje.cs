
using System;
using System.Data;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Podaci.KlaseMapiranja
{
    public static class StavkaUgovoraMapiranje
    {
        public static StavkaUgovora Mapiraj(DataRow red)
        {
            return new StavkaUgovora
            {
                StavkaUgovoraID = Convert.ToInt32(red["StavkaUgovoraID"]),
                UgovorID = Convert.ToInt32(red["UgovorID"]),
                UslugaID = Convert.ToInt32(red["UslugaID"]),
                NazivUsluge = Convert.ToString(red["NazivUsluge"]) ?? string.Empty,
                Kolicina = Convert.ToInt32(red["Kolicina"]),
                JedinicnaCena = Convert.ToDecimal(red["JedinicnaCena"]),
                IznosStavke = Convert.ToDecimal(red["IznosStavke"])
            };
        }
    }
}
