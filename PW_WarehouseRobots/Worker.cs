using Imectools.DBPW_Management.DbMethods;
using Imectools.PWWarehouse.PWContext.Robots;
using System;

namespace PW_WarehouseRobots
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        private static readonly Random _random = new Random();

        public Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }

                try
                {
                    int newRandom = _random.Next(1, 3);
                    _logger.LogInformation($"New Random = {newRandom}");
                    if ( newRandom == 1) // Generates a random number between 1 and 5
                    {
                        await Testing(stoppingToken);
                    }
                    await ProcessNewRecordsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while processing records.");
                }

                await Task.Delay(5000, stoppingToken);
            }
        }

        private async Task<bool> Testing(CancellationToken stoppingToken)
        {
            /*
             * NOTA
             * By calling _scopeFactory.CreateScope(), a new scope is created, which is an isolated DI container. 
             * Any services created within this scope will be disposed of when the scope is disposed.
             * This is particularly useful for background services or workers that run outside of an HTTP request's lifecycle
            */
            try
            {
                // Create a new scope for each operation involving the DbContext
                _logger.LogInformation($"Testing, create a new id: {DateTimeOffset.Now}");
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Resolve the scoped PW_WarehouseContext within the new scope
                    var dbContext = scope.ServiceProvider.GetRequiredService<PW_WarehouseContext>();

                    // Pass the scoped DbContext to your PrintingDBMethods
                    var printing = new PrintingDBMethods(dbContext);

                    // Perform the database operation
                    var next = await printing.CreateTestingRecordToPrintAsync();
                    _logger.LogInformation($"{nameof(Worker)}: Send To Print {(next != null ? next : "null")}");
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProcessNewRecordsAsync");
                return false;
            }
        }
        private async Task ProcessNewRecordsAsync(CancellationToken stoppingToken)
        {
            try
            {
                // Create a new scope for each operation involving the DbContext
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Resolve the scoped PW_WarehouseContext within the new scope
                    var dbContext = scope.ServiceProvider.GetRequiredService<PW_WarehouseContext>();

                    // Pass the scoped DbContext to your PrintingDBMethods
                    var printing = new PrintingDBMethods(dbContext);

                    // Perform the database operation
                    var next = await printing.GetNextRecordAsync(null);
                    _logger.LogInformation($"{nameof(Worker)}: {(next != null ? next.F_ID : "nothing")}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProcessNewRecordsAsync");
            }
        }
    }
}
