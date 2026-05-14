using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AMBAR_DINER.Data;
using AMBAR_DINER.Models;

namespace AMBAR_DINER.Repositories
{
    public class TransferRepository : BaseRepository
    {
        // ============== Получение данных для Combo-боксов ==============

        public DataTable LoadFilials()
        {
            // ИСПРАВЛЕНО: Ad -> FilialAdi
            string query = "SELECT ID, FilialAdi FROM FILIALLAR ORDER BY FilialAdi";
            return GetDataTable(query);
        }

        public DataTable LoadMehsullar()
        {
            // ИСПРАВЛЕНО: Таблица MEHSULLAR -> AMBAR, Колонки Ad -> MEHSUL, QiymetiBasis -> QIYMET
            string query = "SELECT ID, MEHSUL, QIYMET FROM AMBAR ORDER BY MEHSUL";
            return GetDataTable(query);
        }

        public decimal GetMehsulCost(int mehsulId)
        {
            // ИСПРАВЛЕНО: Колонки подтянуты к таблице AMBAR
            string query = "SELECT QIYMET FROM AMBAR WHERE ID = @ID";
            object result = ExecuteScalar(query, cmd => AddParameter(cmd, "@ID", mehsulId));

            if (result != null && decimal.TryParse(result.ToString(), out decimal cost))
                return cost;

            return 0;
        }

        public List<TransferModel> GetAllTransfers()
        {
            List<TransferModel> list = new List<TransferModel>();
            string query = "SELECT * FROM TRANSFER ORDER BY Tarixi DESC";

            DataTable table = GetDataTable(query);
            foreach (DataRow row in table.Rows)
            {
                list.Add(new TransferModel
                {
                    ID = (int)row["ID"],
                    FilialId = (int)row["FilialId"],
                    MehsulId = (int)row["MehsulId"],
                    Miqdar = (decimal)row["Miqdar"],
                    AlisQiymeti = (decimal)row["AlisQiymeti"],
                    SatisQiymeti = (decimal)row["SatisQiymeti"],
                    Tarixi = (DateTime)row["Tarixi"],
                    Mebleh = (decimal)row["Mebleh"]
                });
            }
            return list;
        }

        public bool AddTransfer(TransferModel model)
        {
            string query = @"INSERT INTO TRANSFER (FilialId, MehsulId, Miqdar, AlisQiymeti, SatisQiymeti, Tarixi, Mebleh) 
                             VALUES (@FilialId, @MehsulId, @Miqdar, @AlisQiymeti, @SatisQiymeti, @Tarixi, @Mebleh)";

            ExecuteNonQuery(query, cmd =>
            {
                AddParameter(cmd, "@FilialId", model.FilialId);
                AddParameter(cmd, "@MehsulId", model.MehsulId);
                AddParameter(cmd, "@Miqdar", model.Miqdar);
                AddParameter(cmd, "@AlisQiymeti", model.AlisQiymeti);
                AddParameter(cmd, "@SatisQiymeti", model.SatisQiymeti);
                AddParameter(cmd, "@Tarixi", model.Tarixi);
                AddParameter(cmd, "@Mebleh", model.Mebleh);
            });
            return true;
        }

        public bool DeleteTransfer(int transferId)
        {
            string query = "DELETE FROM TRANSFER WHERE ID = @ID";
            ExecuteNonQuery(query, cmd => AddParameter(cmd, "@ID", transferId));
            return true;
        }
    }
}