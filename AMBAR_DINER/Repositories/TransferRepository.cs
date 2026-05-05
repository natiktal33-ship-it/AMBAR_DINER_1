using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AMBAR_DINER.Data;
using AMBAR_DINER.Models;

namespace AMBAR_DINER.Repositories
{
    public class TransferRepository
    {
        // Используем общую строку подключения из твоего DbHelper
        private readonly string _connectionString = DbHelper.ConnectionString;

        // 1. Метод для получения всех записей (для dgvTRANSFER)
        public List<TransferModel> GetAllTransfers()
        {
            List<TransferModel> list = new List<TransferModel>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM TRANSFER";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new TransferModel
                        {
                            ID = (int)reader["ID"],
                            FilialId = (int)reader["FilialId"],
                            MehsulId = (int)reader["MehsulId"],
                            Miqdar = (decimal)reader["Miqdar"],
                            AlisQiymeti = (decimal)reader["AlisQiymeti"],
                            SatisQiymeti = (decimal)reader["SatisQiymeti"],
                            Tarixi = (DateTime)reader["Tarixi"],
                            Mebleh = (decimal)reader["Mebleh"]
                        });
                    }
                }
            }
            return list;
        }

        // 2. Метод для добавления записи (без транзакции)
        public bool AddTransfer(TransferModel model)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                return AddTransfer(model, conn, null);
            }
        }

        // 3. Метод для добавления записи (с поддержкой транзакции)
        public bool AddTransfer(TransferModel model, SqlConnection conn, SqlTransaction trans)
        {
            string query = @"INSERT INTO TRANSFER (FilialId, MehsulId, Miqdar, AlisQiymeti, SatisQiymeti, Tarixi, Mebleh) 
                             VALUES (@FilialId, @MehsulId, @Miqdar, @AlisQiymeti, @SatisQiymeti, @Tarixi, @Mebleh)";

            SqlCommand cmd = new SqlCommand(query, conn, trans);
            cmd.Parameters.AddWithValue("@FilialId", model.FilialId);
            cmd.Parameters.AddWithValue("@MehsulId", model.MehsulId);
            cmd.Parameters.AddWithValue("@Miqdar", model.Miqdar);
            cmd.Parameters.AddWithValue("@AlisQiymeti", model.AlisQiymeti);
            cmd.Parameters.AddWithValue("@SatisQiymeti", model.SatisQiymeti);
            cmd.Parameters.AddWithValue("@Tarixi", model.Tarixi);
            cmd.Parameters.AddWithValue("@Mebleh", model.Mebleh);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}