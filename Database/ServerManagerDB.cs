
using crystudio.gameserverportal.Models;
using Dapper;
using System.Data;

namespace crystudio.gameserverportal.Database
{
    public class ServerManagerDB : Database, IServerManager
    {
        public ServerManagerDB(string connectionString)
            : base(connectionString)
        { }

        public async Task GetContainer(string serverId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", serverId, DbType.Int32, ParameterDirection.Input);

            await ExecuteStoredProcedureMulti<Container>("dbo.GetContainerById", parameters);
        }

        public async Task InsertContainerRequest(Container container)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@image", container.Image, DbType.String);
            parameters.Add("@tag", container.Tag, DbType.String);
            parameters.Add("@name", container.Name, DbType.String);

            DataTable dtPorts = new DataTable();
            DataTable dtEnvParams = new DataTable();
            dtPorts.Columns.Add("Int", typeof(int));
            dtEnvParams.Columns.Add("Value", typeof(string));
            foreach (var port in container.Ports)
                dtPorts.Rows.Add(port);

            foreach (var param in container.EnvironmentParams)
                dtEnvParams.Rows.Add(param);

            parameters.Add("@ports", dtPorts, DbType.Object, ParameterDirection.Input);
            parameters.Add("@environmentParams", dtEnvParams, DbType.Object, ParameterDirection.Input);

            await ExecuteStoredProcedure("dbo.InsertContainerRequest", parameters);
        }

        public async Task<List<Container>> SelectContainers()
        {
            return await ExecuteStoredProcedureMulti<Container>("dbo.SelectContainers");
        }
    }
}
