using System.Reflection;
using DomainModeling.Web;
using DomainModeling.Web.Endpoints.Encapsulated;
using Microsoft.OpenApi;
using Serilog;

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
builder.Services.AddScoped<DataService>();
builder.Services.AddSwaggerGen(c =>
{
  c.SwaggerDoc("v1", new OpenApiInfo { Title = "Domain Modeling", Version = "v1" });
  c.IncludeXmlComments(Program.XmlCommentsFilePath);
  c.CustomSchemaIds(x => x.FullName);
  c.UseApiEndpoints();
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

// Configure Sample Data

DomainModeling.Web.Endpoints.Anemic.Data.Seed(app.Logger);
DomainModeling.Web.Endpoints.AnemicV2.Data.Seed(app.Logger);
DataService.Seed(app.Logger);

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
