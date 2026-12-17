
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelLjubimci.Podaci.DBUtils;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlaseMapiranja;

namespace HotelLjubimci.Podaci.KlasePristupaPodacima
{
    public class LjubimacPristupPodacima : DBTabela
    {
        public List<Ljubimac> UcitajSve()
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Ljubimac");

            List<Ljubimac> ljubimci = new List<Ljubimac>();

            foreach (DataRow red in tabela.Rows)
                ljubimci.Add(LjubimacMapiranje.Mapiraj(red));

            return ljubimci;
        }

        public Ljubimac? UcitajPoID(int ljubimacID)
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Ljubimac WHERE LjubimacID = @ID",
                new SqlParameter[]
                {
                    new SqlParameter("@ID", ljubimacID)
                });

            if (tabela.Rows.Count == 0)
                return null;

            return LjubimacMapiranje.Mapiraj(tabela.Rows[0]);
        }

        public int Dodaj(Ljubimac ljubimac)
        {
            using SqlConnection konekcija =
                DBKonekcija.KreirajKonekciju();

            using SqlCommand komanda = new SqlCommand(
                @"INSERT INTO Ljubimac
                  (VlasnikID, Ime, Vrsta, Rasa, Pol,
                   StarostUMesecima, Napomena)
                  VALUES
                  (@VlasnikID, @Ime, @Vrsta, @Rasa, @Pol,
                   @StarostUMesecima, @Napomena);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                konekcija);

            komanda.Parameters.AddWithValue(
                "@VlasnikID", ljubimac.VlasnikID);

            komanda.Parameters.AddWithValue("@Ime", ljubimac.Ime);
            komanda.Parameters.AddWithValue("@Vrsta", ljubimac.Vrsta);

            komanda.Parameters.AddWithValue("@Rasa",
                (object?)ljubimac.Rasa ?? DBNull.Value);

            komanda.Parameters.AddWithValue("@Pol",
                (object?)ljubimac.Pol ?? DBNull.Value);

            komanda.Parameters.AddWithValue("@StarostUMesecima",
                (object?)ljubimac.StarostUMesecima ?? DBNull.Value);

            komanda.Parameters.AddWithValue("@Napomena",
                (object?)ljubimac.Napomena ?? DBNull.Value);

            konekcija.Open();

            int noviID = (int)komanda.ExecuteScalar()!;

            return noviID;
        }
    }
}
