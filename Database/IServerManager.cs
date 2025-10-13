using crystudio.gameserverportal.Models;

namespace crystudio.gameserverportal.Database
{
    public interface IServerManager
    {
        Task<List<Container>> SelectContainers();
        Task InsertContainerRequest(Container container);
        Task GetContainer(string serverId);
    }
}
