
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelLjubimci.Podaci.DBUtils;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlaseMapiranja;

namespace HotelLjubimci.Podaci.KlasePristupaPodacimaSQL
{
    public class UgovorSQLPristupPodacima
    {
        public List<Ugovor> UcitajSve()
        {
            List<Ugovor> ugovori = new List<Ugovor>();

            using SqlConnection konekcija = DBKonekcija.KreirajKonekciju();
            using SqlCommand komanda = new SqlCommand(
                "dbo.UcitajSveUgovore", konekcija);

            komanda.CommandType = CommandType.StoredProcedure;

            konekcija.Open();

            using SqlDataReader citac = komanda.ExecuteReader();

            DataTable tabela = new DataTable();
            tabela.Load(citac);

            foreach (DataRow red in tabela.Rows)
            {
                ugovori.Add(UgovorMapiranje.Mapiraj(red));
            }

            return ugovori;
        }

        public Ugovor? UcitajPoID(int ugovorID)
        {
            using SqlConnection konekcija = DBKonekcija.KreirajKonekciju();
            using SqlCommand komanda = new SqlCommand(
                "dbo.UcitajUgovorPoID", konekcija);

            komanda.CommandType = CommandType.StoredProcedure;
            komanda.Parameters.Add("@UgovorID", SqlDbType.Int).Value = ugovorID;

            konekcija.Open();

            using SqlDataReader citac = komanda.ExecuteReader();

            DataTable tabela = new DataTable();
            tabela.Load(citac);

            if (tabela.Rows.Count == 0)
                return null;

            return UgovorMapiranje.Mapiraj(tabela.Rows[0]);
        }
    }
}
