using System;
using System.Data;
using System.Data.SqlClient;
using AMBAR_DINER.Data;

namespace AMBAR_DINER.Repositories
{
    /// <summary>
    /// Базовый класс для всех Repository - единообразное управление подключениями и ошибками
    /// </summary>
    public abstract class BaseRepository
    {
        protected readonly string ConnectionString = DbHelper.ConnectionString;

        /// <summary>
        /// Получить новое подключение к БД
        /// </summary>
        protected SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Выполнить SQL команду без возврата данных (INSERT, UPDATE, DELETE)
        /// </summary>
        protected void ExecuteNonQuery(string query, Action<SqlCommand> configureCommand = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        configureCommand?.Invoke(cmd);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    Logger.LogError(ex, $"ExecuteNonQuery failed: {query}");
                    throw;
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, $"Unexpected error in ExecuteNonQuery: {query}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Выполнить SQL команду с транзакцией (для сложных операций)
        /// </summary>
        protected void ExecuteNonQueryWithTransaction(Action<SqlConnection, SqlTransaction> action)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        action(conn, transaction);
                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
                        Logger.LogError(ex, "Transaction rolled back due to SqlException");
                        throw;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Logger.LogError(ex, "Transaction rolled back due to unexpected error");
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Получить DataTable из SQL запроса
        /// </summary>
        protected DataTable GetDataTable(string query, Action<SqlCommand> configureCommand = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        configureCommand?.Invoke(adapter.SelectCommand);
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
                catch (SqlException ex)
                {
                    Logger.LogError(ex, $"GetDataTable failed: {query}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Выполнить SQL запрос и получить скалярное значение (SELECT TOP 1 с одним полем)
        /// </summary>
        protected object ExecuteScalar(string query, Action<SqlCommand> configureCommand = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        configureCommand?.Invoke(cmd);
                        return cmd.ExecuteScalar();
                    }
                }
                catch (SqlException ex)
                {
                    Logger.LogError(ex, $"ExecuteScalar failed: {query}");
                    throw;
                }
            }
        }

        /// <summary>
        /// Добавить параметр к SQL команде
        /// </summary>
        protected void AddParameter(SqlCommand cmd, string paramName, object value)
        {
            if (value == null)
                value = DBNull.Value;

            cmd.Parameters.AddWithValue(paramName, value);
        }
    }
}
