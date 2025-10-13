using crystudio.gameserverportal.Database;
using crystudio.gameserverportal.Models;
using Docker.DotNet;
using Docker.DotNet.Models;


//using Docker.DotNet;
//using Docker.DotNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace crystudio.gameserverportal.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ServerManagerController : ControllerBase
    {
        private readonly ILogger<ServerManagerController> logger;
        private readonly IDockerClient dockerClient;
        private readonly IServerManager dbContext;

        public ServerManagerController(ILogger<ServerManagerController> logger,IDockerClient dockerClient, IServerManager dbContext)
        {
            this.logger = logger;
            this.dockerClient = dockerClient;
            this.dbContext = dbContext;
        }

        [HttpGet]
        [Route("api/[controller]/List")]
        [ProducesResponseType(typeof(List<Container>), 200)]
        public async Task<IActionResult> List()
        {
            try
            {
                //IList<ContainerListResponse> containers = await dockerClient.Containers.ListContainersAsync(
                //new ContainersListParameters()
                //{
                //    Limit = 10,
                //});

                List<Container> containers = await dbContext.SelectContainers();

                return Ok(containers);
            }
            catch (Exception)
            {
                return BadRequest("Failed to load servers");
            }
        }

        [HttpPost]
        [Route("api/[controller]/Create")]
        public async Task<IActionResult> Create(Container request)
        {
            try
            {
                await dbContext.InsertContainerRequest(request);

                var tag = string.IsNullOrEmpty(request.Tag) ? "latest" : request.Tag;
                await dockerClient.Images.CreateImageAsync(
                    new ImagesCreateParameters
                    {
                        FromImage = request.Image,
                        Tag = tag
                    },
                    null,
                    new Progress<JSONMessage>(m => Console.WriteLine(m.Status))
                );

                Dictionary<string, IList<PortBinding>> portBindings = new Dictionary<string, IList<PortBinding>>();
                Dictionary<string, EmptyStruct> exposedPorts = new Dictionary<string, EmptyStruct>();
                foreach (int port in request.Ports)
                {
                    string portProtocol = $"{port}/udp";
                    List<PortBinding> hostPorts = new List<PortBinding>();
                    hostPorts.Add(new PortBinding { HostPort = port.ToString() });

                    portBindings.Add(portProtocol, hostPorts);

                    exposedPorts.Add(portProtocol, default);
                }

                var createResponse = await dockerClient.Containers.CreateContainerAsync(new CreateContainerParameters
                {
                    Image = $"{request.Image}:{tag}",
                    Name = request.Name ?? $"container_{Guid.NewGuid():N}",
                    ExposedPorts = exposedPorts,
                    HostConfig = new HostConfig
                    {
                        PortBindings = portBindings
                    },
                    Env = new List<string>
                    {
                        "WORLD_NAME='Core Keeper Server'",
                        "MAX_PLAYERS=5"
                    }
                });

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("api/[controller]/Start")]
        public async Task<IActionResult> Start(string serverId)
        {
            try
            {
                //await dockerClient.Containers.StartContainerAsync(serverId, new ContainerStartParameters());
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("api/[controller]/Stop")]
        public async Task<IActionResult> Kill(Guid serverId)
        {
            return Ok();
        }

        [HttpGet]
        [Route("api/[controller]/Pause")]
        public async Task<IActionResult> Pause(Guid serverId)
        {
            return Ok();
        }
    }
}
