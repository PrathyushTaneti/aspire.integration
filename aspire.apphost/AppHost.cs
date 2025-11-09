

internal class Program
{
    private async static Task Main(string[] args)
    {
        IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(args);

        IResourceBuilder<SqlServerDatabaseResource> sql = builder.AddSqlServer("sqlserver")
                                                        .WithDataVolume()
                                                        .WithLifetime(ContainerLifetime.Persistent)
                                                        .WithHostPort(5454)
                                                        .AddDatabase("aspire-db");

        await builder.Build().RunAsync();
    }
}