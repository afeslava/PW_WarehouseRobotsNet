using Imectools.PWWarehouse.PWContext.Robots;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PW_WarehoseRobots;
using PW_WarehouseRobots;
using PW_WarehouseRobots.Clases;
using PW_WarehouseRobots.Interfases;

var builder = Host.CreateApplicationBuilder(args);

// Connection string for DbContext
string connectionString = builder.Configuration.GetConnectionString("PWWarehouseConnectionString");

// Register DbContext with DI
builder.Services.AddDbContext<PW_WarehouseContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.CommandTimeout(60); // Set command timeout to 60 seconds
    }));

builder.Services.AddSingleton<IPrinterConnectionFactory, PrinterConnectionFactory>();

//builder.Services.AddTransient<IPrinterClient, PrinterClient>();
//builder.Services.AddTransient<IPrinterConnection, SocketPrinterConnection>(); // or UsbPrinterConnection, SerialPrinterConnection


// Register the Worker as a hosted service
builder.Services.AddHostedService<Worker>();

// Build and run the host
var host = builder.Build();
host.Run();
