
using System;
using System.Data;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Podaci.KlaseMapiranja
{
    public static class UslugaMapiranje
    {
        public static Usluga Mapiraj(DataRow red)
        {
            return new Usluga
            {
                UslugaID = Convert.ToInt32(red["UslugaID"]),
                Naziv = Convert.ToString(red["Naziv"]) ?? string.Empty,
                Opis = red["Opis"] == DBNull.Value
                    ? null : Convert.ToString(red["Opis"]),
                Cena = Convert.ToDecimal(red["Cena"])
            };
        }
    }
}
