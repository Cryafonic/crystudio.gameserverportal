CREATE TABLE [dbo].[ContainerPorts]
(
    [Id]                INT     IDENTITY(1,1) PRIMARY KEY,
    [ContainerId]       INT     NOT NULL,
    [Port]              INT     NOT NULL,
    FOREIGN KEY (ContainerId) REFERENCES Containers(Id) ON DELETE CASCADE
)
