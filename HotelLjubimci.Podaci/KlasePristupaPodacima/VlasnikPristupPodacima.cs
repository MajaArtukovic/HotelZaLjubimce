
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelLjubimci.Podaci.DBUtils;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlaseMapiranja;

namespace HotelLjubimci.Podaci.KlasePristupaPodacima
{
    public class VlasnikPristupPodacima : DBTabela
    {
        public List<Vlasnik> UcitajSve()
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Vlasnik");

            List<Vlasnik> vlasnici = new List<Vlasnik>();

            foreach (DataRow red in tabela.Rows)
                vlasnici.Add(VlasnikMapiranje.Mapiraj(red));

            return vlasnici;
        }

        public Vlasnik? UcitajPoID(int vlasnikID)
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Vlasnik WHERE VlasnikID = @ID",
                new SqlParameter[]
                {
                    new SqlParameter("@ID", vlasnikID)
                });

            if (tabela.Rows.Count == 0)
                return null;

            return VlasnikMapiranje.Mapiraj(tabela.Rows[0]);
        }

        public int Dodaj(Vlasnik vlasnik)
        {
            using SqlConnection konekcija =
                DBKonekcija.KreirajKonekciju();

            using SqlCommand komanda = new SqlCommand(
                @"INSERT INTO Vlasnik
                  (Ime, Prezime, Telefon, Email, Adresa)
                  VALUES
                  (@Ime, @Prezime, @Telefon, @Email, @Adresa);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                konekcija);

            komanda.Parameters.AddWithValue("@Ime", vlasnik.Ime);
            komanda.Parameters.AddWithValue("@Prezime", vlasnik.Prezime);
            komanda.Parameters.AddWithValue("@Telefon", vlasnik.Telefon);
            komanda.Parameters.AddWithValue("@Email",
                (object?)vlasnik.Email ?? DBNull.Value);
            komanda.Parameters.AddWithValue("@Adresa",
                (object?)vlasnik.Adresa ?? DBNull.Value);

            konekcija.Open();

            int noviID = (int)komanda.ExecuteScalar()!;

            return noviID;
        }
    }
}
