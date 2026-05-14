using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using AMBAR_DINER.Repositories;

namespace AMBAR_DINER.Services
{
    /// <summary>
    /// Service для Transfer операций - бизнес логика и валидация
    /// </summary>
    public class TransferService
    {
        private readonly TransferRepository _transferRepo = new TransferRepository();
        private readonly AmbarRepository _ambarRepo = new AmbarRepository();
        private readonly QazancRepository _qazancRepo = new QazancRepository();
        private readonly HesablarRepository _hesablarRepo = new HesablarRepository(DbHelper.ConnectionString);
        private readonly TransferValidator _validator = new TransferValidator();

        // ============== Получение данных для UI ==============

        /// <summary>
        /// Получить список филиалов для combo-боксов
        /// </summary>
        public DataTable GetFilials()
        {
            try
            {
                return _transferRepo.LoadFilials();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "GetFilials");
                throw;
            }
        }

        /// <summary>
        /// Получить список товаров для combo-боксов
        /// </summary>
        public DataTable GetMehsullar()
        {
            try
            {
                return _transferRepo.LoadMehsullar();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "GetMehsullar");
                throw;
            }
        }

        /// <summary>
        /// Получить стоимость товара (QiymetiBasis) для расчета Mebleh
        /// </summary>
        public decimal GetMehsulCost(int mehsulId)
        {
            try
            {
                return _transferRepo.GetMehsulCost(mehsulId);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"GetMehsulCost for mehsulId={mehsulId}");
                throw;
            }
        }

        // ============== Валидация и расчеты ==============

        /// <summary>
        /// Валидировать данные Transfer перед добавлением
        /// </summary>
        public void ValidateTransferData(int filialId, int mehsulId, decimal miqdar, 
                                        decimal alisQiymeti, decimal satisQiymeti, DateTime tarixi)
        {
            try
            {
                _validator.ValidateFilialId(filialId);
                _validator.ValidateMehsulId(mehsulId);
                _validator.ValidateMiqdar(miqdar);
                _validator.ValidateAlisQiymeti(alisQiymeti);
                _validator.ValidateSatisQiymeti(satisQiymeti);
                _validator.ValidateTarixi(tarixi);
            }
            catch (ArgumentException ex)
            {
                Logger.LogWarning($"Validation failed: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Расчет Mebleh (сумма платежа) = Мiqdar * SatisQiymeti
        /// </summary>
        public decimal CalculateMebleh(decimal miqdar, decimal satisQiymeti)
        {
            if (miqdar <= 0 || satisQiymeti <= 0)
                throw new ArgumentException("Miqdar və Satış qiyməti 0-dan böyük olmalıdır");

            return miqdar * satisQiymeti;
        }

        // ============== Основные операции ==============

        /// <summary>
        /// Выполнить Transfer операцию (добавление с транзакцией)
        /// </summary>
        public void ExecuteTransfer(TransferModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model), "Transfer modeli null ola bilməz");

            // Валидация
            ValidateTransferData(model.FilialId, model.MehsulId, model.Miqdar, 
                                model.AlisQiymeti, model.SatisQiymeti, model.Tarixi);

            // Расчет Mebleh
            model.Mebleh = CalculateMebleh(model.Miqdar, model.SatisQiymeti);

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Проверка остатка на складе
                        decimal currentStock = GetStock(model.MehsulId, conn, transaction);
                        _validator.ValidateStockAvailable(currentStock, model.Miqdar);

                        // 2. Уменьшаем остаток на складе
                        UpdateStock(model.MehsulId, -model.Miqdar, conn, transaction);

                        // 3. Добавляем запись в TRANSFER
                        _transferRepo.AddTransfer(model);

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
                        Logger.LogInfo($"Transfer added: Filial={model.FilialId}, Mehsul={model.MehsulId}, Miqdar={model.Miqdar}");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError(ex, "ExecuteTransfer");
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Удалить Transfer запись
        /// </summary>
        public void DeleteTransfer(int transferId)
        {
            if (transferId <= 0)
                throw new ArgumentException("Transfer ID должен быть > 0", nameof(transferId));

            try
            {
                _transferRepo.DeleteTransfer(transferId);
                Logger.LogInfo($"Transfer deleted: ID={transferId}");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"DeleteTransfer ID={transferId}");
                throw;
            }
        }

        /// <summary>
        /// Получить все Transfer записи
        /// </summary>
        public List<TransferModel> GetAllTransfers()
        {
            try
            {
                return _transferRepo.GetAllTransfers();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "GetAllTransfers");
                throw;
            }
        }

        // ============== Helper методы ==============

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

        /// <summary>
        /// Получить общую Marja (прибыль) за период
        /// </summary>
        public decimal GetTotalMarja()
        {
            var qazancList = _qazancRepo.GetAll();
            return qazancList.Sum(x => x.Marja);
        }
    }
}