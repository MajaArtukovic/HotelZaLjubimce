
using System;
using System.Data;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Podaci.KlaseMapiranja
{
    public static class KorisnikMapiranje
    {
        public static Korisnik Mapiraj(DataRow red)
        {
            return new Korisnik
            {
                KorisnikID = Convert.ToInt32(red["KorisnikID"]),
                Ime = Convert.ToString(red["Ime"]) ?? string.Empty,
                Prezime = Convert.ToString(red["Prezime"]) ?? string.Empty,
                KorisnickoIme = Convert.ToString(red["KorisnickoIme"]) ?? string.Empty,
                Lozinka = Convert.ToString(red["Lozinka"]) ?? string.Empty,
                Uloga = Convert.ToString(red["Uloga"]) ?? string.Empty
            };
        }
    }
}
