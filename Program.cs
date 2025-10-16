using crystudio.gameserverportal.Database;
using Docker.DotNet;
using System.Security.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

string connectionString = builder.Configuration.GetConnectionString("Default") ?? string.Empty;

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        builder =>
        {
            builder.WithOrigins("http://localhost:4201")
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});

builder.Services.AddSingleton<IDockerClient>(_ =>
{
    var uri = Environment.OSVersion.Platform == PlatformID.Unix
        ? new Uri("unix:///var/run/docker.sock")     // Linux / macOS
        : new Uri("npipe://./pipe/docker_engine");   // Windows

    return new DockerClientConfiguration(uri).CreateClient();
});

builder.Services.AddTransient<IServerManager>(s => new ServerManagerDB(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
