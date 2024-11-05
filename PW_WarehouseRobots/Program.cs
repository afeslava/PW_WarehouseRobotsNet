using Imectools.PWWarehouse.PWContext.Robots;
using Microsoft.EntityFrameworkCore;
using PW_WarehouseRobots;

var builder = Host.CreateApplicationBuilder(args);
// Conexión
string connectionString = builder.Configuration.GetConnectionString("PWWarehouseConnectionString");
// Register the DbContext with the DI container
//builder.Services.AddDbContext<PW_WarehouseContext>(options =>
//    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<PW_WarehouseContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.CommandTimeout(60); // Set command timeout to 60 seconds
    }));



builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
