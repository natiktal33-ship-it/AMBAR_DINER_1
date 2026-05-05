using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AMBAR_DINER.Models;

namespace AMBAR_DINER.Repositories
{
    public class HesablarRepository
    {
        private readonly string _connectionString;

        public void UpdateFilialDebt(int filialId, decimal sumAmount)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                UpdateFilialDebt(filialId, sumAmount, conn, null);
            }
        }
        public HesablarRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void UpdateFilialDebt(int filialId, decimal sumAmount, SqlConnection conn, SqlTransaction transaction)
        {
            string sql = @"IF EXISTS (SELECT 1 FROM HESABLAR WHERE FilialId = @fId)
                   UPDATE HESABLAR 
                   SET ToplamBorcu = ToplamBorcu + @sum 
                   WHERE FilialId = @fId
                   ELSE
                   INSERT INTO HESABLAR (FilialId, ToplamBorcu, Odenilen, Tarix) 
                   VALUES (@fId, @sum, 0, GETDATE())";

            SqlCommand cmd;

            if (transaction != null)
                cmd = new SqlCommand(sql, conn, transaction);
            else
                cmd = new SqlCommand(sql, conn);

            using (cmd)
            {
                cmd.Parameters.Add("@fId", SqlDbType.Int).Value = filialId;
                cmd.Parameters.Add("@sum", SqlDbType.Decimal).Value = sumAmount;

                cmd.ExecuteNonQuery();
            }
        }

        public List<Hesablar> GetAll()
        {
            List<Hesablar> list = new List<Hesablar>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT Id, FilialId, ToplamBorcu, Odenilen, Tarix FROM HESABLAR ORDER BY Tarix DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Hesablar
                        {
                            Id = (int)reader["Id"],
                            FilialId = (int)reader["FilialId"],
                            ToplamBorcu = reader["ToplamBorcu"] != DBNull.Value ? Convert.ToDecimal(reader["ToplamBorcu"]) : 0,
                            Odenilen = reader["Odenilen"] != DBNull.Value ? Convert.ToDecimal(reader["Odenilen"]) : 0,
                            Tarix = Convert.ToDateTime(reader["Tarix"])
                        });
                    }
                }
            }

            return list;
        }
    }
}