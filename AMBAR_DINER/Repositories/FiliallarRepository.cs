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

        public FiliallarRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Загрузка всех филиалов
        public List<Filiallar> GetAll()
        {
            List<Filiallar> list = new List<Filiallar>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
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

        // Добавление (ELAVE_ET)
        public void Add(Filiallar f)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO FILIALLAR (FilialAdi, Unvan, Admin, Nomresi) VALUES (@Name, @Addr, @Adm, @Num)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Name", f.FilialAdi);
                cmd.Parameters.AddWithValue("@Addr", (object)f.Unvan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Adm", (object)f.Admin ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Num", (object)f.Nomresi ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Обновление (REDAKTOR)
        public void Update(Filiallar f)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "UPDATE FILIALLAR SET FilialAdi=@Name, Unvan=@Addr, Admin=@Adm, Nomresi=@Num WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", f.Id);
                cmd.Parameters.AddWithValue("@Name", f.FilialAdi);
                cmd.Parameters.AddWithValue("@Addr", (object)f.Unvan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Adm", (object)f.Admin ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Num", (object)f.Nomresi ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Удаление (SIL)
        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM FILIALLAR WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Поиск (AXTAR)
        public List<Filiallar> Search(string text)
        {
            List<Filiallar> list = new List<Filiallar>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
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
    }
}