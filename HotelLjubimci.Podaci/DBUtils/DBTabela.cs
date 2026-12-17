
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace HotelLjubimci.Podaci.DBUtils
{
    public class DBTabela
    {
        protected int IzvrsiUpit(string upit, SqlParameter[]? parametri = null)
        {
            using SqlConnection konekcija = DBKonekcija.KreirajKonekciju();
            using SqlCommand komanda = new SqlCommand(upit, konekcija);

            if (parametri != null)
            {
                komanda.Parameters.AddRange(parametri);
            }

            konekcija.Open();

            return komanda.ExecuteNonQuery();
        }

        protected DataTable UcitajPodatke(string upit, SqlParameter[]? parametri = null)
        {
            using SqlConnection konekcija = DBKonekcija.KreirajKonekciju();
            using SqlCommand komanda = new SqlCommand(upit, konekcija);

            if (parametri != null)
            {
                komanda.Parameters.AddRange(parametri);
            }

            using SqlDataAdapter adapter = new SqlDataAdapter(komanda);

            DataTable tabela = new DataTable();
            adapter.Fill(tabela);

            return tabela;
        }

        protected void IzvrsiTransakciju(
            Action<SqlConnection, SqlTransaction> operacija)
        {
            using SqlConnection konekcija = DBKonekcija.KreirajKonekciju();

            konekcija.Open();

            using SqlTransaction transakcija = konekcija.BeginTransaction();

            try
            {
                operacija(konekcija, transakcija);
                transakcija.Commit();
            }
            catch
            {
                transakcija.Rollback();
                throw;
            }
        }
    }
}
