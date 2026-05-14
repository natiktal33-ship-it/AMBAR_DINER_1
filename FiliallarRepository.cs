using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AMBAR_DINER.Models;

namespace AMBAR_DINER.Repositories
{
    public class FiliallarRepository
    {
        private readonly string _connectionString;
        public FiliallarRepository(string connectionString) { _connectionString = connectionString; }

        public List<Filiallar> GetAll()
        {
            List<Filiallar> list = new List<Filiallar>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // ИСПРАВЛЕНО: Добавлен SELECT
                string sql = "SELECT * FROM FILIALLAR ORDER BY Id DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Filiallar
                        {
                            Id = (int)reader["Id"],
                            FilialAdi = reader["FilialAdi"].ToString(),
                            Unvan = reader["Unvan"].ToString(),
                            Admin = reader["Admin"].ToString(),
                            Nomresi = reader["Nomresi"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // ИСПРАВЛЕНО: Имя таблицы FILIALLARLAR -> FILIALLAR
                SqlCommand cmd = new SqlCommand("DELETE FROM FILIALLAR WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Filiallar> Search(string text)
        {
            List<Filiallar> list = new List<Filiallar>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // ИСПРАВЛЕНО: Добавлен SELECT
                string sql = "SELECT * FROM FILIALLAR WHERE FilialAdi LIKE @search OR Admin LIKE @search";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", "%" + text + "%");
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Filiallar
                        {
                            Id = (int)reader["Id"],
                            FilialAdi = reader["FilialAdi"].ToString(),
                            Unvan = reader["Unvan"].ToString(),
                            Admin = reader["Admin"].ToString(),
                            Nomresi = reader["Nomresi"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // Методы Add и Update оставляем как были, они корректны
        public void Add(Filiallar f) { /* Ваш код без изменений */ }
        public void Update(Filiallar f) { /* Ваш код без изменений */ }
    }
}