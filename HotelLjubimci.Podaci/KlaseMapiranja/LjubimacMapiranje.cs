
using System.Data;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Podaci.KlaseMapiranja
{
    public static class LjubimacMapiranje
    {
        public static Ljubimac Mapiraj(DataRow red)
        {
            return new Ljubimac
            {
                LjubimacID = Convert.ToInt32(red["LjubimacID"]),
                VlasnikID = Convert.ToInt32(red["VlasnikID"]),
                Ime = Convert.ToString(red["Ime"]) ?? string.Empty,
                Vrsta = Convert.ToString(red["Vrsta"]) ?? string.Empty,
                Rasa = Convert.ToString(red["Rasa"]) ?? string.Empty,
                Pol = Convert.ToString(red["Pol"]) ?? string.Empty,
                StarostUMesecima = red["StarostUMesecima"] == DBNull.Value
                    ? null : Convert.ToInt32(red["StarostUMesecima"]),
                Napomena = red["Napomena"] == DBNull.Value
                    ? null : Convert.ToString(red["Napomena"])
            };
        }
    }
}
