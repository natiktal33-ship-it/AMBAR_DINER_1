using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AMBAR_DINER.Models;

namespace AMBAR_DINER.Repositories
{
    public class FirmalarRepository
    {
        private readonly string _connectionString;

        public FirmalarRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Получение всех записей
        public List<Firmalar> GetAll()
        {
            List<Firmalar> list = new List<Firmalar>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM FIRMALAR ORDER BY Id DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Firmalar
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FirmaAdi = reader["FirmaAdi"].ToString(),
                            MesulSexs = reader["MesulSexs"].ToString(),
                            Elaqe = reader["Elaqe"].ToString(),
                            Unvan = reader["Unvan"].ToString(),
                            Voen = reader["Voen"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // Добавление (ELAVE_ET)
        public void Add(Firmalar firma)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO FIRMALAR (FirmaAdi, MesulSexs, Elaqe, Unvan, Voen) " +
                             "VALUES (@FirmaAdi, @MesulSexs, @Elaqe, @Unvan, @Voen)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@FirmaAdi", firma.FirmaAdi);
                cmd.Parameters.AddWithValue("@MesulSexs", (object)firma.MesulSexs ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Elaqe", (object)firma.Elaqe ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Unvan", (object)firma.Unvan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Voen", (object)firma.Voen ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Удаление (SIL)
        public void Delete(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM FIRMALAR WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Поиск (AXTAR)
        public List<Firmalar> Search(string text)
        {
            List<Firmalar> list = new List<Firmalar>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM FIRMALAR WHERE FirmaAdi LIKE @search OR MesulSexs LIKE @search";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", "%" + text + "%");
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Firmalar
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FirmaAdi = reader["FirmaAdi"].ToString(),
                            MesulSexs = reader["MesulSexs"].ToString(),
                            Elaqe = reader["Elaqe"].ToString(),
                            Unvan = reader["Unvan"].ToString(),
                            Voen = reader["Voen"].ToString()
                        });
                    }
                }
            }
            return list;
        }
    }
}