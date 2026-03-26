using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Core;
using Ulgen.Api.Extensions;
using Ulgen.Api.HostedServices;
using Ulgen.Core.Application;
using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Services;
using Ulgen.Infra.Data;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddHttpClient("Ulgen", c =>
{
    c.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.AddSingleton<IIngestionRulesProvider>(sp =>
{
    var env = sp.GetRequiredService<IHostEnvironment>();
    var path = Path.Combine(env.ContentRootPath, "ingestion-rules.json");
    return new JsonFileIngestionRulesProvider(path);
});
builder.Services.AddHostedService<SeedScrapeHostedService>();
builder.Services.AddHostedService<FileIngestionHostedService>();
builder.Services.AddHostedService<SematicHostedService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//builder.Services.AddHttpLogging();
Logger log = new LoggerConfiguration()
    .WriteTo.Console()
    //.WriteTo.Seq(builder.Configuration["SeqServerUrl:Url"])
    .WriteTo.File("logs/log.txt")
    //.WriteTo.pr(
    //connectionString: builder.Configuration.GetConnectionString("MySqlServer")
    //, tableName: "logs"
    //, autoCreateTable: true
    //, options: new MariaDBSinkOptions
    //{
    //    PropertiesToColumnsMapping =
    //    {
    //        ["UserName"] = "UserName",
    //        ["IPAddress"] = "IPAddress"
    //    }
    //})
    .Enrich.FromLogContext()
    //.Enrich.With<CustomUserNameColumn>()
    .MinimumLevel.Information()
    .CreateLogger();
builder.Host.UseSerilog(log);
var app = builder.Build();
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<UlgenDbContext>();
//    if (context.Database.GetPendingMigrations().Any())
//    {
//        context.Database.Migrate();
//    }
//}
if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
//app.UseHttpLogging();
app.UseHttpsRedirection();
app.ConfigureExceptionHandler<Program>(app.Services.GetRequiredService<ILogger<Program>>());
app.UseSerilogRequestLogging();
app.UseAuthorization();
app.MapControllers();
app.Run();
