using Imectools.PWWarehouse.PWContext.Robots;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PW_WarehoseRobots;
using PW_WarehouseRobots;

var builder = Host.CreateApplicationBuilder(args);

// Connection string for DbContext
string connectionString = builder.Configuration.GetConnectionString("PWWarehouseConnectionString");

// Register DbContext with DI
builder.Services.AddDbContext<PW_WarehouseContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.CommandTimeout(60); // Set command timeout to 60 seconds
    }));

// Register SocketPrinterClient as a scoped service
builder.Services.AddScoped<SocketPrinterClient>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var logger = provider.GetRequiredService<ILogger<SocketPrinterClient>>();

    // Retrieve printer settings from configuration
    string printerIp = configuration["PrinterSettings:IpAddress"];
    int printerPort = int.Parse(configuration["PrinterSettings:Port"]);

    return new SocketPrinterClient(printerIp, printerPort, logger);
});

// Register the Worker as a hosted service
builder.Services.AddHostedService<Worker>();

// Build and run the host
var host = builder.Build();
host.Run();
