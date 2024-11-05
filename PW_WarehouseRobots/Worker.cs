using Imectools.PWWarehouse.PWContext.Robots;
using Imectools.DBPW_Management.DbMethods;
namespace PW_WarehouseRobots
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly PW_WarehouseContext _context;

        public Worker(ILogger<Worker> logger,  PW_WarehouseContext dbContext)
        {
            _logger = logger;
            _context = dbContext;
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
                    await ProcessNewRecordsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while processing records.");
                }

                await Task.Delay(1000, stoppingToken);
            }
        }
        private async Task ProcessNewRecordsAsync(CancellationToken stoppingToken)
        {
            try
            {
                Imectools.DBPW_Management.DbMethods.PrintingDBMethods printing = new PrintingDBMethods(_context);
                var next = await printing.GetNextRecord(null);
                _logger.LogInformation($"{nameof(Worker)}: {(next != null ? next.F_ID : "nothing")}");


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProcessNewRecordsAsync");
                return;
            }
        }
    }
}
