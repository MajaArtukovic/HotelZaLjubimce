using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelLjubimci.Podaci.DBUtils;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlaseMapiranja;

namespace HotelLjubimci.Podaci.KlasePristupaPodacima
{
    public class UslugaPristupPodacima : DBTabela
    {
        public List<Usluga> UcitajSve()
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Usluga");

            List<Usluga> usluge = new List<Usluga>();

            foreach (DataRow red in tabela.Rows)
                usluge.Add(UslugaMapiranje.Mapiraj(red));

            return usluge;
        }

        public Usluga? UcitajPoID(int uslugaID)
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Usluga WHERE UslugaID = @ID",
                new SqlParameter[]
                {
                    new SqlParameter("@ID", uslugaID)
                });

            if (tabela.Rows.Count == 0)
                return null;

            return UslugaMapiranje.Mapiraj(tabela.Rows[0]);
        }
    }
}