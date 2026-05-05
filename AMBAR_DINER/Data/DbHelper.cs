using System.Data.SqlClient;

namespace AMBAR_DINER.Data
{
    public static class DbHelper
    {
        // Единая строка подключения для всего проекта
        public static string ConnectionString =
            @"Server=LAPTOP-N4M801J7\SQLEXPRESS;Database=AMBAR_DINER;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}