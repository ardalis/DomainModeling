var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin();

var database = postgres.AddDatabase("domainmodeling");

builder.AddDotnetProject("web", "../DomainModeling.Web/DomainModeling.Web.csproj")
    .WithReference(database)
    .WaitFor(database)
    .WithUrlForEndpoint("https", url => url.Url = "/swagger");

builder.Build().Run();
