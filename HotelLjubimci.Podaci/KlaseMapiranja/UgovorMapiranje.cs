
using System;
using System.Data;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Podaci.KlaseMapiranja
{
    public static class UgovorMapiranje
    {
        public static Ugovor Mapiraj(DataRow red)
        {
            return new Ugovor
            {
                UgovorID = Convert.ToInt32(red["UgovorID"]),
                LjubimacID = Convert.ToInt32(red["LjubimacID"]),
                TipSmestajaID = Convert.ToInt32(red["TipSmestajaID"]),
                KorisnikID = Convert.ToInt32(red["KorisnikID"]),
                DatumPrijema = Convert.ToDateTime(red["DatumPrijema"]),
                DatumPreuzimanja = Convert.ToDateTime(red["DatumPreuzimanja"]),
                BrojDana = Convert.ToInt32(red["BrojDana"]),
                CenaPoDanu = Convert.ToDecimal(red["CenaPoDanu"]),
                CenaSmestaja = Convert.ToDecimal(red["CenaSmestaja"]),
                UkupnoDodatneUsluge = Convert.ToDecimal(red["UkupnoDodatneUsluge"]),
                UkupanIznos = Convert.ToDecimal(red["UkupanIznos"]),
                PopustProcenat = Convert.ToDecimal(red["PopustProcenat"]),
                IznosPopusta = Convert.ToDecimal(red["IznosPopusta"]),
                IznosZaPlacanje = Convert.ToDecimal(red["IznosZaPlacanje"])
            };
        }
    }
}
