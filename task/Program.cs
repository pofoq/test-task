using Microsoft.EntityFrameworkCore;
using task;
using task.Data;
using task.Services;

var builder = Host.CreateApplicationBuilder(args);
var services = builder.Services;

services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

//services.AddLogging(logging =>
//{
//    logging.ClearProviders();
//    logging.AddConsole();
//});

var cs = builder.Configuration.GetConnectionString("DefaultConnection");

services.AddDbContext<DellinDictionaryDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

services.AddScoped<ITerminalService, TerminalService>();
services.AddScoped<ITerminalImportService, TerminalImportService>();
services.AddScoped<ITerminalBulkRepository, TerminalBulkRepository>();
services.AddHostedService<Worker>();

var host = builder.Build();

DbInitializer.Initialize(host.Services);

host.Run();
