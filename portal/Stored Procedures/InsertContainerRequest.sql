CREATE PROCEDURE [dbo].[InsertContainerRequest] (
	@image NVARCHAR(255),
	@tag NVARCHAR(255),
	@name NVARCHAR(255),
	@ports [dbo].[IntTypeTable] readonly,
	@environmentParams [dbo].[NvarcharTypeTable] readonly
)
AS
BEGIN
	insert into dbo.Containers ([Image], Tag, [Name])
	values (@image, @tag, @name);

	declare @containerId int = scope_identity();

	insert into dbo.ContainerPorts (ContainerId, [Port])
	select @containerId, [Int]
	from @ports;

	insert into dbo.ContainerEnvironmentParams (ContainerId, EnvParam)
	select @containerId, [Value]
	from @environmentParams;
END
