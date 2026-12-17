
using System;
using System.Data;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Podaci.KlaseMapiranja
{
    public static class TipSmestajaMapiranje
    {
        public static TipSmestaja Mapiraj(DataRow red)
        {
            return new TipSmestaja
            {
                TipSmestajaID = Convert.ToInt32(red["TipSmestajaID"]),
                Naziv = Convert.ToString(red["Naziv"]) ?? string.Empty,
                Opis = red["Opis"] == DBNull.Value
                    ? null : Convert.ToString(red["Opis"]),
                CenaPoDanu = Convert.ToDecimal(red["CenaPoDanu"])
            };
        }
    }
}
