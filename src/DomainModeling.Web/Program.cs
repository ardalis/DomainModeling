using System.Reflection;
using DomainModeling.Web;
using DomainModeling.Web.Data;
using DomainModeling.Web.Endpoints.Encapsulated;
using Microsoft.OpenApi;
using Serilog;
using V2 = DomainModeling.Web.Endpoints.EncapsulatedV2;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// writeToProviders keeps the OpenTelemetry logger from ServiceDefaults so logs reach the Aspire dashboard
builder.Host.UseSerilog((ctx, lc) => lc
    .WriteTo.Console(), writeToProviders: true);

// Add services to the container.

builder.Services.AddControllers(options =>
{
  options.UseNamespaceRouteToken();
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);
// Sample data lives in Postgres; schemas are created and seeded by the DomainModeling.MigrationService AppHost step.
builder.Services.AddDomainModelingData(DomainModelingData.GetRequiredConnectionString(builder.Configuration));
builder.Services.AddScoped<IDomainEventDispatcher, MediatorDomainEventDispatcher>();
builder.Services.AddScoped<
  DomainModeling.Web.Endpoints.EncapsulatedV2.IDomainEventDispatcher,
  DomainModeling.Web.Endpoints.EncapsulatedV2.MediatorDomainEventDispatcher>();
builder.Services.AddHealthChecks()
  .AddDbContextCheck<EncapsulatedDbContext>("postgres", tags: ["ready"]);
builder.Services.AddSwaggerGen(c =>
{
  c.SwaggerDoc("v1", new OpenApiInfo { Title = "Domain Modeling", Version = "v1" });
  c.IncludeXmlComments(Program.XmlCommentsFilePath);
  c.CustomSchemaIds(x => x.FullName);
  c.UseApiEndpoints();
  // EncapsulatedV2's Vogen value objects serialize as plain ints and strings; show them that way in Swagger.
  // (Vogen can generate this mapping, but its generated class name clashes with Ardalis.ApiEndpoints.Swashbuckle.)
  c.MapType<V2.ProjectId>(() => new OpenApiSchema { Type = JsonSchemaType.Integer, Format = "int32" });
  c.MapType<V2.ToDoItemId>(() => new OpenApiSchema { Type = JsonSchemaType.Integer, Format = "int32" });
  c.MapType<V2.ProjectName>(() => new OpenApiSchema { Type = JsonSchemaType.String, MaxLength = V2.ProjectName.MaxLength });
  c.MapType<V2.ToDoItemName>(() => new OpenApiSchema { Type = JsonSchemaType.String, MaxLength = V2.ToDoItemName.MaxLength });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapDefaultEndpoints();

app.Run();

public partial class Program
{
  static string XmlCommentsFilePath
  {
    get
    {
      var basePath = AppContext.BaseDirectory;
      var fileName = typeof(Program).GetTypeInfo().Assembly.GetName().Name + ".xml";
      return Path.Combine(basePath, fileName);
    }
  }
}
