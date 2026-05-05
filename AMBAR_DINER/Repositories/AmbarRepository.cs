using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace AMBAR_DINER.Repositories
{
    public class AmbarRepository
    {
        // 1. Метод для получения ВСЕХ данных (для таблицы dgvAmbar)
        public DataTable GetAll()
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string query = "SELECT * FROM AMBAR";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                try
                {
                    conn.Open();
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    throw new Exception("Ошибка при чтении из БД: " + ex.Message);
                }
                return dt;
            }
        }

        // 2. Метод для ДОБАВЛЕНИЯ нового товара
        public void Add(Ambar ambar)
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string query = @"INSERT INTO AMBAR (KategoriyaId, FirmaId, VahidId, Barkod, MalinAdi, Qiymet, Miqdar, GirishTarixi, BitmeTarixi, Status) 
                                VALUES (@KID, @FID, @VID, @Barcode, @Name, @Price, @Count, @DateG, @DateB, @Status)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@KID", ambar.KATEGORIYAID);
                cmd.Parameters.AddWithValue("@FID", ambar.FIRMAID);
                cmd.Parameters.AddWithValue("@VID", ambar.VAHIDID);
                cmd.Parameters.AddWithValue("@Barcode", ambar.BARKOD ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Name", ambar.MALINADI);
                cmd.Parameters.AddWithValue("@Price", ambar.QIYMET);
                cmd.Parameters.AddWithValue("@Count", ambar.MIQDAR);
                cmd.Parameters.AddWithValue("@DateG", ambar.GIRISHTARIXI);
                cmd.Parameters.AddWithValue("@DateB", ambar.BITMETARIXI);
                cmd.Parameters.AddWithValue("@Status", ambar.STATUS ?? (object)DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // 3. Получение товара по ID
        public Ambar GetById(int id, SqlConnection conn, SqlTransaction trans)
        {
            string query = "SELECT * FROM AMBAR WHERE ID = @id";
            SqlCommand cmd = new SqlCommand(query, conn, trans);
            cmd.Parameters.AddWithValue("@id", id);

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new Ambar
                    {
                        ID = (int)reader["ID"],
                        QIYMET = (decimal)reader["Qiymet"],
                        MIQDAR = (decimal)reader["Miqdar"]
                    };
                }
            }
            return null;
        }

        // 4. Уменьшение остатка
        public void DecreaseStock(int id, decimal miqdar, SqlConnection conn, SqlTransaction trans)
        {
            string query = "UPDATE AMBAR SET Miqdar = Miqdar - @miqdar WHERE ID = @id";
            SqlCommand cmd = new SqlCommand(query, conn, trans);
            cmd.Parameters.AddWithValue("@miqdar", miqdar);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}