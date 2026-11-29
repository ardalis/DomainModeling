using DomainModeling.MigrationService;
using DomainModeling.Web.Data;

// Applies the EF Core migrations (and seed data) for every sample schema, then exits.
// The AppHost runs this before starting the web app.
var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddDomainModelingData(DomainModelingData.GetRequiredConnectionString(builder.Configuration));
builder.Services.AddHostedService<MigrationWorker>();

var host = builder.Build();
host.Run();
