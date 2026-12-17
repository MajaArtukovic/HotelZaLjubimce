using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelLjubimci.Podaci.DBUtils;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlaseMapiranja;

namespace HotelLjubimci.Podaci.KlasePristupaPodacima
{
    public class TipSmestajaPristupPodacima : DBTabela
    {
        public List<TipSmestaja> UcitajSve()
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM TipSmestaja");

            List<TipSmestaja> tipovi = new List<TipSmestaja>();

            foreach (DataRow red in tabela.Rows)
                tipovi.Add(TipSmestajaMapiranje.Mapiraj(red));

            return tipovi;
        }

        public TipSmestaja? UcitajPoID(int tipSmestajaID)
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM TipSmestaja WHERE TipSmestajaID = @ID",
                new SqlParameter[]
                {
                    new SqlParameter("@ID", tipSmestajaID)
                });

            if (tabela.Rows.Count == 0)
                return null;

            return TipSmestajaMapiranje.Mapiraj(tabela.Rows[0]);
        }
    }
}