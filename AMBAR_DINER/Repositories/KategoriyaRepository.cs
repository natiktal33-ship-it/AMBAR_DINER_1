using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace AMBAR_DINER.Repositories
{
    public class KategoriyaRepository
    {
        // Добавление новой категории
        public void Add(Kategoriya kat)
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string query = "INSERT INTO KATEGORIYA (KategoriyaAdi) VALUES (@Name)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", kat.KategoriyaAdi);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Получение всех категорий для таблицы (DataGridView)
        public List<Kategoriya> GetAll()
        {
            List<Kategoriya> list = new List<Kategoriya>();
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string query = "SELECT * FROM KATEGORIYA";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Kategoriya
                    {
                        Id = (int)dr["Id"],
                        KategoriyaAdi = dr["KategoriyaAdi"].ToString()
                    });
                }
            }
            return list;
        }
    }
}