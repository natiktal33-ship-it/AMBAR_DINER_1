using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AMBAR_DINER.Models;

namespace AMBAR_DINER.Repositories
{
    public class XerclerRepository
    {
        private readonly string _connectionString;

        public XerclerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Получение всех записей
        public List<Xercler> GetAll()
        {
            List<Xercler> list = new List<Xercler>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM XERCLER ORDER BY Tarix DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Xercler
                        {
                            Id = (int)reader["Id"],
                            XercAdi = reader["XercAdi"].ToString(),
                            Summa = Convert.ToDecimal(reader["Summa"]),
                            Tarix = Convert.ToDateTime(reader["Tarix"]),
                            Qeyd = reader["Qeyd"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // Добавление новой записи
        public void Add(Xercler x)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO XERCLER (XercAdi, Summa, Tarix, Qeyd) VALUES (@name, @sum, @date, @note)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", x.XercAdi);
                cmd.Parameters.AddWithValue("@sum", x.Summa);
                cmd.Parameters.AddWithValue("@date", x.Tarix);
                cmd.Parameters.AddWithValue("@note", (object)x.Qeyd ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Обновление существующей записи
        public void Update(Xercler x)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "UPDATE XERCLER SET XercAdi=@name, Summa=@sum, Tarix=@date, Qeyd=@note WHERE Id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", x.Id);
                cmd.Parameters.AddWithValue("@name", x.XercAdi);
                cmd.Parameters.AddWithValue("@sum", x.Summa);
                cmd.Parameters.AddWithValue("@date", x.Tarix);
                cmd.Parameters.AddWithValue("@note", (object)x.Qeyd ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Удаление записи
        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM XERCLER WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}