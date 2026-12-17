using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlasePristupaPodacima;
using Microsoft.AspNetCore.Identity;

namespace HotelLjubimci.Servisi
{
    public class AutentifikacijaServis
    {
        private readonly KorisnikPristupPodacima _korisnikPodaci = new();

        private readonly PasswordHasher<Korisnik> _hasher = new();


        public Korisnik? PrijaviKorisnika(
            string korisnickoIme,
            string lozinka)
        {
            var korisnik = _korisnikPodaci.UcitajPoKorisnickomImenu(
                korisnickoIme.Trim());

            if (korisnik == null)
                return null;

            try
            {
                var rezultat = _hasher.VerifyHashedPassword(
                    korisnik,
                    korisnik.Lozinka,
                    lozinka);

                if (rezultat == PasswordVerificationResult.Failed)
                    return null;

                if (rezultat == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    string noviHash = _hasher.HashPassword(korisnik, lozinka);

                    _korisnikPodaci.PromeniLozinku(
                        korisnik.KorisnikID,
                        noviHash);
                }

                return korisnik;
            }
            catch (FormatException)
            {
                return null;
            }
        }

    }
}