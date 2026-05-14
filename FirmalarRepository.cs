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

        public List<Firmalar> GetAll()
        {
            List<Firmalar> list = new List<Firmalar>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // Поля из БД: Id, Firma, MesulSexs, ElaqeNomresi, Unvan, VION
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
                            FirmaAdi = reader["Firma"].ToString(), // Маппинг: БД(Firma) -> Код(FirmaAdi)
                            MesulSexs = reader["MesulSexs"].ToString(),
                            Elaqe = reader["ElaqeNomresi"].ToString(), // БД(ElaqeNomresi) -> Код(Elaqe)
                            Unvan = reader["Unvan"].ToString(),
                            Voen = reader["VION"].ToString() // БД(VION) -> Код(Voen)
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Firmalar firma)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // В скобках указываем ТОЧНЫЕ имена из скриншота базы данных
                string sql = "INSERT INTO FIRMALAR (Firma, MesulSexs, ElaqeNomresi, Unvan, VION) " +
                             "VALUES (@Firma, @MesulSexs, @Elaqe, @Unvan, @Voen)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Firma", firma.FirmaAdi);
                cmd.Parameters.AddWithValue("@MesulSexs", (object)firma.MesulSexs ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Elaqe", (object)firma.Elaqe ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Unvan", (object)firma.Unvan ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Voen", (object)firma.Voen ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Firmalar> Search(string text)
        {
            List<Firmalar> list = new List<Firmalar>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // Поиск по колонке 'Firma' вместо 'FirmaAdi'
                string sql = "SELECT * FROM FIRMALAR WHERE Firma LIKE @search OR MesulSexs LIKE @search";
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
                            FirmaAdi = reader["Firma"].ToString(),
                            MesulSexs = reader["MesulSexs"].ToString(),
                            Elaqe = reader["ElaqeNomresi"].ToString(),
                            Unvan = reader["Unvan"].ToString(),
                            Voen = reader["VION"].ToString()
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
                string sql = "DELETE FROM FIRMALAR WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}