using System;
using System.Data.SqlClient;
using System.Linq;
using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using AMBAR_DINER.Repositories;

namespace AMBAR_DINER.Services
{
    public class TransferService
    {
        private readonly TransferRepository _transferRepo = new TransferRepository();
        private readonly AmbarRepository _ambarRepo = new AmbarRepository();
        private readonly QazancRepository _qazancRepo = new QazancRepository();
        private readonly HesablarRepository _hesablarRepo = new HesablarRepository(DbHelper.ConnectionString);

        public void ExecuteTransfer(TransferModel model)
        {
            if (model == null)
                throw new Exception("Məlumat boşdur!");

            model.Mebleh = model.Miqdar * model.SatisQiymeti;

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Проверка остатка на складе
                        decimal currentStock = GetStock(model.MehsulId, conn, transaction);
                        if (currentStock < model.Miqdar)
                            throw new Exception($"Anbarda kifayət qədər məhsul yoxdur! Qalan: {currentStock}");

                        // 2. Уменьшаем остаток на складе
                        UpdateStock(model.MehsulId, -model.Miqdar, conn, transaction);

                        // 3. Добавляем запись в TRANSFER
                        _transferRepo.AddTransfer(model, conn, transaction);

                        // 4. Добавляем запись в QAZANC (без Marja в БД)
                        var qazanc = new Qazanc
                        {
                            FilialId = model.FilialId,
                            MehsulId = model.MehsulId,
                            Miqdar = model.Miqdar,
                            AlisQiymeti = model.AlisQiymeti,
                            SatisQiymeti = model.SatisQiymeti,
                            Tarix = model.Tarixi
                        };
                        _qazancRepo.Add(qazanc, conn, transaction);

                        // 5. Увеличиваем долг филиала
                        _hesablarRepo.UpdateFilialDebt(model.FilialId, model.Mebleh, conn, transaction);

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError(ex, "ExecuteTransfer Error");
                        throw;
                    }
                }
            }
        }

        private decimal GetStock(int mehsulId, SqlConnection conn, SqlTransaction transaction)
        {
            string sql = "SELECT Miqdar FROM AMBAR WHERE Id = @id";
            SqlCommand cmd = new SqlCommand(sql, conn, transaction);
            cmd.Parameters.AddWithValue("@id", mehsulId);
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToDecimal(result) : 0;
        }

        private void UpdateStock(int mehsulId, decimal change, SqlConnection conn, SqlTransaction transaction)
        {
            string sql = "UPDATE AMBAR SET Miqdar = Miqdar + @change WHERE Id = @id";
            SqlCommand cmd = new SqlCommand(sql, conn, transaction);
            cmd.Parameters.AddWithValue("@change", change);
            cmd.Parameters.AddWithValue("@id", mehsulId);
            cmd.ExecuteNonQuery();
        }

        public decimal GetTotalMarja()
        {
            var qazancList = _qazancRepo.GetAll();
            return qazancList.Sum(x => x.Marja);
        }
    }
}