
using Microsoft.Data.SqlClient;

namespace HotelLjubimci.Podaci.DBUtils
{
    public static class DBKonekcija
    {
        private static readonly string connectionString =
            "Server=localhost;Database=HotelLjubimciDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string VratiKonekcioniString()
        {
            return connectionString;
        }

        public static SqlConnection KreirajKonekciju()
        {
            return new SqlConnection(connectionString);
        }
    }
}
