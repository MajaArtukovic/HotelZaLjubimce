
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelLjubimci.Podaci.DBUtils;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlaseMapiranja;

namespace HotelLjubimci.Podaci.KlasePristupaPodacima
{
    public class KorisnikPristupPodacima : DBTabela
    {
        public List<Korisnik> UcitajSve()
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Korisnik ORDER BY Prezime, Ime");

            List<Korisnik> korisnici = new List<Korisnik>();

            foreach (DataRow red in tabela.Rows)
                korisnici.Add(KorisnikMapiranje.Mapiraj(red));

            return korisnici;
        }

        public List<Korisnik> UcitajSveBezLozinki()
        {
            DataTable tabela = UcitajPodatke(
                @"SELECT KorisnikID, Ime, Prezime,
                         KorisnickoIme, Uloga
                  FROM Korisnik
                  ORDER BY Prezime, Ime");

            List<Korisnik> korisnici = new List<Korisnik>();

            foreach (DataRow red in tabela.Rows)
            {
                korisnici.Add(new Korisnik
                {
                    KorisnikID = Convert.ToInt32(red["KorisnikID"]),
                    Ime = Convert.ToString(red["Ime"]) ?? string.Empty,
                    Prezime = Convert.ToString(red["Prezime"]) ?? string.Empty,
                    KorisnickoIme = Convert.ToString(red["KorisnickoIme"]) ?? string.Empty,
                    Uloga = Convert.ToString(red["Uloga"]) ?? string.Empty,
                    Lozinka = string.Empty
                });
            }

            return korisnici;
        }

        public Korisnik? UcitajPoID(int korisnikID)
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Korisnik WHERE KorisnikID = @ID",
                new SqlParameter[]
                {
                    new SqlParameter("@ID", korisnikID)
                });

            if (tabela.Rows.Count == 0)
                return null;

            return KorisnikMapiranje.Mapiraj(tabela.Rows[0]);
        }

        public Korisnik? UcitajPoKorisnickomImenu(string korisnickoIme)
        {
            DataTable tabela = UcitajPodatke(
                @"SELECT * FROM Korisnik
                  WHERE KorisnickoIme = @KorisnickoIme",
                new SqlParameter[]
                {
                    new SqlParameter("@KorisnickoIme", korisnickoIme)
                });

            if (tabela.Rows.Count == 0)
                return null;

            return KorisnikMapiranje.Mapiraj(tabela.Rows[0]);
        }

        public bool PostojiKorisnickoIme(string korisnickoIme)
        {
            DataTable tabela = UcitajPodatke(
                @"SELECT KorisnikID
                  FROM Korisnik
                  WHERE KorisnickoIme = @KorisnickoIme",
                new SqlParameter[]
                {
                    new SqlParameter("@KorisnickoIme", korisnickoIme)
                });

            return tabela.Rows.Count > 0;
        }

        public bool Dodaj(Korisnik korisnik)
        {
            try
            {
                int brojRedova = IzvrsiUpit(
                    @"INSERT INTO Korisnik
                      (Ime, Prezime, KorisnickoIme, Lozinka, Uloga)
                      VALUES
                      (@Ime, @Prezime, @KorisnickoIme, @Lozinka, @Uloga)",
                    new SqlParameter[]
                    {
                        new SqlParameter("@Ime", korisnik.Ime),
                        new SqlParameter("@Prezime", korisnik.Prezime),
                        new SqlParameter("@KorisnickoIme", korisnik.KorisnickoIme),
                        new SqlParameter("@Lozinka", korisnik.Lozinka),
                        new SqlParameter("@Uloga", korisnik.Uloga)
                    });

                return brojRedova > 0;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return false;
            }
        }

        public void PromeniLozinku(int korisnikID, string novaLozinka)
        {
            IzvrsiUpit(
                @"UPDATE Korisnik
                  SET Lozinka = @Lozinka
                  WHERE KorisnikID = @ID",
                new SqlParameter[]
                {
                    new SqlParameter("@Lozinka", novaLozinka),
                    new SqlParameter("@ID", korisnikID)
                });
        }
    }
}
