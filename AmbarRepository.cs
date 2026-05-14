using AMBAR_DINER.Data;
using AMBAR_DINER.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace AMBAR_DINER.Repositories
{
    public class AmbarRepository
    {
        /// <summary>
        /// Получение всех данных из таблицы AMBAR
        /// </summary>
        public DataTable GetAll()
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string query = "SELECT * FROM AMBAR";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                try
                {
                    conn.Open();
                    adapter.Fill(dt);
                }
                catch (Exception ex)
                {
                    throw new Exception("Ошибки при чтении из БД: " + ex.Message);
                }
                return dt;
            }
        }

        /// <summary>
        /// Добавление новой записи (Учтен регистр колонок из БД)
        /// </summary>
        public void Add(Ambar ambar)
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
            {
                string query = @"INSERT INTO AMBAR (KategoriyaId, FirmaId, VahidId, Barkod, MEHSUL, Qiymet, Miqdar, GirishTarixi, BitmeTarixi, Status) 
                                VALUES (@KID, @FID, @VID, @Barcode, @Name, @Price, @Count, @DateG, @DateB, @Status)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@KID", ambar.KATEGORIYAID);
                cmd.Parameters.AddWithValue("@FID", ambar.FIRMAID);
                cmd.Parameters.AddWithValue("@VID", ambar.VAHIDID);
                cmd.Parameters.AddWithValue("@Barcode", (object)ambar.BARKOD ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Name", ambar.MEHSUL);
                cmd.Parameters.AddWithValue("@Price", ambar.QIYMET);
                cmd.Parameters.AddWithValue("@Count", ambar.MIQDAR);
                cmd.Parameters.AddWithValue("@DateG", ambar.GIRISHTARIXI);
                cmd.Parameters.AddWithValue("@DateB", ambar.BITMETARIXI);
                cmd.Parameters.AddWithValue("@Status", (object)ambar.STATUS ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Удаление записи по ID
        /// </summary>
        public void Delete(int id)
        {
            using (var connection = DbHelper.GetConnection())
            {
                string query = "DELETE FROM AMBAR WHERE Id = @ID"; // В БД Id с большой буквы
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", id);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Обновление существующей записи
        /// </summary>
        public void Update(Ambar ambar)
        {
            using (var connection = DbHelper.GetConnection())
            {
                string query = @"UPDATE AMBAR SET 
                        KategoriyaId = @KID,
                        FirmaId = @FID,
                        VahidId = @VID,
                        MEHSUL = @MEHSUL,
                        Barkod = @BARKOD,
                        Qiymet = @QIYMET,
                        Miqdar = @MIQDAR,
                        GirishTarixi = @GIRISHTARIXI,
                        BitmeTarixi = @BITMETARIXI,
                        Status = @STATUS
                        WHERE Id = @ID";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID", ambar.ID);
                    command.Parameters.AddWithValue("@KID", ambar.KATEGORIYAID);
                    command.Parameters.AddWithValue("@FID", ambar.FIRMAID);
                    command.Parameters.AddWithValue("@VID", ambar.VAHIDID);
                    command.Parameters.AddWithValue("@MEHSUL", ambar.MEHSUL);
                    command.Parameters.AddWithValue("@BARKOD", ambar.BARKOD);
                    command.Parameters.AddWithValue("@QIYMET", ambar.QIYMET);
                    command.Parameters.AddWithValue("@MIQDAR", ambar.MIQDAR);
                    command.Parameters.AddWithValue("@GIRISHTARIXI", ambar.GIRISHTARIXI);
                    command.Parameters.AddWithValue("@BITMETARIXI", ambar.BITMETARIXI);
                    command.Parameters.AddWithValue("@STATUS", ambar.STATUS);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Поиск товаров (ОСТАВЛЕН ОДИН ЭКЗЕМПЛЯР)
        /// </summary>
        public List<Ambar> Search(string searchText)
        {
            List<Ambar> results = new List<Ambar>();
            using (var connection = DbHelper.GetConnection())
            {
                string query = @"SELECT * FROM AMBAR 
                                WHERE MEHSUL LIKE @SearchText 
                                OR Barkod LIKE @SearchText 
                                OR Status LIKE @SearchText";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(new Ambar
                            {
                                ID = Convert.ToInt32(reader["Id"]),
                                KATEGORIYAID = Convert.ToInt32(reader["KategoriyaId"]),
                                FIRMAID = Convert.ToInt32(reader["FirmaId"]),
                                VAHIDID = Convert.ToInt32(reader["VahidId"]),
                                MEHSUL = reader["MEHSUL"].ToString(),
                                BARKOD = reader["Barkod"].ToString(),
                                QIYMET = Convert.ToDecimal(reader["Qiymet"]),
                                MIQDAR = Convert.ToDecimal(reader["Miqdar"]),
                                GIRISHTARIXI = Convert.ToDateTime(reader["GirishTarixi"]),
                                BITMETARIXI = Convert.ToDateTime(reader["BitmeTarixi"]),
                                STATUS = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }
            return results;
        }
    }
}