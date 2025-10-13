CREATE TABLE [dbo].[ContainerEnvironmentParams]
(
	[Id]                INT             IDENTITY(1,1) PRIMARY KEY,
    [ContainerId]       INT             NOT NULL,
    [EnvParam]          NVARCHAR(255)   NOT NULL,
    FOREIGN KEY (ContainerId) REFERENCES Containers(Id) ON DELETE CASCADE
)
