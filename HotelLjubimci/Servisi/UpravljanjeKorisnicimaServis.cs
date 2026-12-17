
using System;
using System.Collections.Generic;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlasePristupaPodacima;
using Microsoft.AspNetCore.Identity;

namespace HotelLjubimci.Servisi
{
    public class UpravljanjeKorisnicimaServis
    {
        private readonly KorisnikPristupPodacima _korisnikPodaci = new();

        private readonly PasswordHasher<Korisnik> _hasher = new();

        public List<Korisnik> UcitajSve()
        {
            return _korisnikPodaci.UcitajSveBezLozinki();
        }

        public bool KreirajKorisnika(
            string ime,
            string prezime,
            string korisnickoIme,
            string lozinka,
            string uloga)
        {
            ime = ime.Trim();
            prezime = prezime.Trim();
            korisnickoIme = korisnickoIme.Trim();
            uloga = uloga.Trim();

            if (string.IsNullOrWhiteSpace(ime) ||
                string.IsNullOrWhiteSpace(prezime) ||
                string.IsNullOrWhiteSpace(korisnickoIme) ||
                string.IsNullOrWhiteSpace(lozinka))
            {
                throw new ArgumentException(
                    "Sva obavezna polja moraju biti popunjena.");
            }

            if (uloga != "Administrator" && uloga != "Zaposleni")
            {
                throw new ArgumentException("Izabrana uloga nije dozvoljena.");
            }

            if (_korisnikPodaci.PostojiKorisnickoIme(korisnickoIme))
                return false;

            Korisnik noviKorisnik = new Korisnik
            {
                Ime = ime,
                Prezime = prezime,
                KorisnickoIme = korisnickoIme,
                Uloga = uloga
            };

            
            noviKorisnik.Lozinka =
                _hasher.HashPassword(noviKorisnik, lozinka);

            return _korisnikPodaci.Dodaj(noviKorisnik);
        }
    }
}
