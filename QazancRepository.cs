using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace AMBAR_DINER.Repositories
{
    public class QazancRepository
    {
        public List<Qazanc> GetAll()
        {
            var list = new List<Qazanc>();
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string sql = "SELECT * FROM QAZANC ORDER BY Tarix DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Qazanc
                        {
                            Id = (int)reader["Id"],
                            FilialId = (int)reader["FilialId"],
                            MehsulId = (int)reader["MehsulId"],
                            Miqdar = (decimal)reader["Miqdar"],
                            AlisQiymeti = (decimal)reader["AlisQiymeti"],
                            SatisQiymeti = (decimal)reader["SatisQiymeti"],
                            Tarix = (DateTime)reader["Tarix"]
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Qazanc q, SqlConnection conn = null, SqlTransaction trans = null)
        {
            string sql = @"INSERT INTO QAZANC (FilialId, MehsulId, Miqdar, AlisQiymeti, SatisQiymeti, Tarix) 
                           VALUES (@FilialId, @MehsulId, @Miqdar, @AlisQiymeti, @SatisQiymeti, @Tarix)";

            if (conn == null)
            {
                using (SqlConnection newConn = DbHelper.GetConnection())
                {
                    newConn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, newConn))
                    {
                        AddParameters(cmd, q);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            else
            {
                SqlCommand cmd = new SqlCommand(sql, conn, trans);
                AddParameters(cmd, q);
                cmd.ExecuteNonQuery();
            }
        }

        private void AddParameters(SqlCommand cmd, Qazanc q)
        {
            cmd.Parameters.AddWithValue("@FilialId", q.FilialId);
            cmd.Parameters.AddWithValue("@MehsulId", q.MehsulId);
            cmd.Parameters.AddWithValue("@Miqdar", q.Miqdar);
            cmd.Parameters.AddWithValue("@AlisQiymeti", q.AlisQiymeti);
            cmd.Parameters.AddWithValue("@SatisQiymeti", q.SatisQiymeti);
            cmd.Parameters.AddWithValue("@Tarix", q.Tarix);
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string sql = "DELETE FROM QAZANC WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}