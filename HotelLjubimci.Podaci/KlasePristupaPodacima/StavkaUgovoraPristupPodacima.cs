using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelLjubimci.Podaci.DBUtils;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlaseMapiranja;

namespace HotelLjubimci.Podaci.KlasePristupaPodacima
{
    public class StavkaUgovoraPristupPodacima : DBTabela
    {
        public List<StavkaUgovora> UcitajSve()
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM StavkaUgovora ORDER BY UgovorID");

            List<StavkaUgovora> stavke =
                new List<StavkaUgovora>();

            foreach (DataRow red in tabela.Rows)
                stavke.Add(StavkaUgovoraMapiranje.Mapiraj(red));

            return stavke;
        }

        public List<StavkaUgovora> UcitajPoUgovoru(int ugovorID)
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM StavkaUgovora WHERE UgovorID = @ID",
                new SqlParameter[]
                {
                    new SqlParameter("@ID", ugovorID)
                });

            List<StavkaUgovora> stavke =
                new List<StavkaUgovora>();

            foreach (DataRow red in tabela.Rows)
                stavke.Add(StavkaUgovoraMapiranje.Mapiraj(red));

            return stavke;
        }
    }
}