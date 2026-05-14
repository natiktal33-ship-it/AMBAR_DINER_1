using System.Configuration;
using System.Data.SqlClient;

namespace AMBAR_DINER.Data
{
    public static class DbHelper
    {
        // Берём строку из App.config — не менять здесь, менять в App.config
        public static string ConnectionString =
            ConfigurationManager.ConnectionStrings["AmbarDinerDB"]?.ConnectionString
            ?? @"Server=.\SQLEXPRESS;Database=AMBAR_DINER;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}