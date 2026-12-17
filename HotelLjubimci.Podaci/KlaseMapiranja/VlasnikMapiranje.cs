
using System;
using System.Data;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Podaci.KlaseMapiranja
{
    public static class VlasnikMapiranje
    {
        public static Vlasnik Mapiraj(DataRow red)
        {
            return new Vlasnik
            {
                VlasnikID = Convert.ToInt32(red["VlasnikID"]),
                Ime = Convert.ToString(red["Ime"]) ?? string.Empty,
                Prezime = Convert.ToString(red["Prezime"]) ?? string.Empty,
                Telefon = Convert.ToString(red["Telefon"]) ?? string.Empty,
                Email = red["Email"] == DBNull.Value
                    ? null : Convert.ToString(red["Email"]),
                Adresa = red["Adresa"] == DBNull.Value
                    ? null : Convert.ToString(red["Adresa"])
            };
        }
    }
}
