using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace AMBAR_DINER.Repositories
{
    public interface IIsciRepository
    {
        void Update(Isci isci);
        void Delete(int id);
        void Save();
        List<Isci> GetAll();
        void Add(Isci isci);
    }

    public class IsciRepository : IIsciRepository
    {
        public IsciRepository()
        {
        }

        // Метод обновления
        public void Update(Isci isci)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                string sql = @"UPDATE ISCI SET
            AdiSoyadi=@AdiSoyadi, DogumTarixi=@DogumTarixi, Cins=@Cins,
            Unvan=@Unvan, ElaqeNomresi=@ElaqeNomresi, IsSaatlari=@IsSaatlari,
            IsGunleri=@IsGunleri, AldigiMaas=@AldigiMaas
            WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", isci.Id);
                cmd.Parameters.AddWithValue("@AdiSoyadi", isci.AdiSoyadi);
                cmd.Parameters.AddWithValue("@DogumTarixi", (object)isci.DogumTarixi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Cins", isci.Cins ?? "");
                cmd.Parameters.AddWithValue("@Unvan", isci.Unvan ?? "");
                cmd.Parameters.AddWithValue("@ElaqeNomresi", isci.ElaqeNomresi ?? "");
                cmd.Parameters.AddWithValue("@IsSaatlari", isci.IsSaatlari ?? "");
                cmd.Parameters.AddWithValue("@IsGunleri", isci.IsGunleri ?? "");
                cmd.Parameters.AddWithValue("@AldigiMaas", isci.AldigiMaas);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM ISCI WHERE Id=@Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Очень важно: изменения вступят в силу только после SaveChanges
        public void Save()
        {
            // В текущей архитектуре используется прямое SQL, поэтому Save() не требует действия
        }

        public List<Isci> GetAll()
        {
            List<Isci> list = new List<Isci>();
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string query = "SELECT * FROM ISCI";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Isci
                        {
                            Id = (int)dr["Id"],
                            AdiSoyadi = dr["AdiSoyadi"].ToString(),
                            DogumTarixi = dr["DogumTarixi"] as DateTime?,
                            Cins = dr["Cins"].ToString(),
                            Unvan = dr["Unvan"].ToString(),
                            ElaqeNomresi = dr["ElaqeNomresi"].ToString(),
                            IsSaatlari = dr["IsSaatlari"].ToString(),
                            IsGunleri = dr["IsGunleri"].ToString(),
                            AldigiMaas = dr["AldigiMaas"] != DBNull.Value ? Convert.ToDecimal(dr["AldigiMaas"]) : 0
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Isci isci)
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string query = @"INSERT INTO ISCI (AdiSoyadi, DogumTarixi, Cins, Unvan, ElaqeNomresi, IsSaatlari, IsGunleri, AldigiMaas) 
                                VALUES (@Name, @Birth, @Gender, @Address, @Phone, @Hours, @Days, @Salary)";

                SqlCommand cmd = new SqlCommand(query, conn);

                // Важно: проверяем на null, чтобы база не выдала ошибку
                cmd.Parameters.AddWithValue("@Name", isci.AdiSoyadi ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Birth", isci.DogumTarixi ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gender", isci.Cins ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", isci.Unvan ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", isci.ElaqeNomresi ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Hours", isci.IsSaatlari ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Days", isci.IsGunleri ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Salary", isci.AldigiMaas);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}