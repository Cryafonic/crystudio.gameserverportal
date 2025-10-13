using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace crystudio.gameserverportal.Database
{
    public class Database
    {
        public Database(string connectionString)
        {
            ConnectionString = connectionString;
        }
        private string ConnectionString { get; set; }

        public async Task<List<T>> ExecuteStoredProcedureMulti<T>(string storedProc, DynamicParameters? parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                var list = await conn.QueryAsync<T>(storedProc, parameters, commandType: CommandType.StoredProcedure);

                return list.ToList();
            }
        }
        public async Task<T> ExecuteStoredProcedureSingle<T>(string storedProc, DynamicParameters? parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                var item = await conn.QueryFirstAsync<T>(storedProc, parameters, commandType: CommandType.StoredProcedure);

                return item;
            }
        }
        public async Task ExecuteStoredProcedure(string storedProc, DynamicParameters parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Execute(storedProc, parameters, commandType: CommandType.StoredProcedure);

                await Task.CompletedTask;
            }
        }
    }
}
