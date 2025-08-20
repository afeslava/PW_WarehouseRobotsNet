using Imectools.DBPW_Management.DbMethods;
using Imectools.PWWarehouse.Entities;
using Imectools.PWWarehouse.PWContext.Robots;
using PW_WarehoseRobots;
using PW_WarehouseRobots.Interfases;
using System;

namespace PW_WarehouseRobots
{
    /// <summary>
    /// El worker esta encargado de realizar la impresión de los registros en la cola de impresión.
    /// </summary>
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IPrinterConnectionFactory _printerConnectionFactory;

        private static readonly Random _random = new Random();

        public Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory, IPrinterConnectionFactory printerConnectionFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _printerConnectionFactory = printerConnectionFactory;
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
                    //int newRandom = _random.Next(1, 6);
                    //_logger.LogInformation($"New Random = {newRandom}");
                    //if (newRandom == 1) // Generates a random number between 1 and 5
                    //{
                    //    await Testing(stoppingToken);
                    //}
                    var nextToPrint = await ProcessNewRecordsAsync(stoppingToken);
                    if (nextToPrint != null)
                    {
                        await SendToPrint(nextToPrint);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while processing records.");
                }

                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task<bool> Testing(CancellationToken stoppingToken)
        {
            try
            {
                var originalColor = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Red; // Choose your color
                _logger.LogInformation($"\r\n Creating a new id: {DateTimeOffset.Now}");
                Console.ForegroundColor = originalColor; // Reset color to the original

                using (var scope = _scopeFactory.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<PW_WarehouseContext>();
                    var printing = new PrintingDBMethods(dbContext);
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

        private async Task<PRINTERS_QUEUE?> ProcessNewRecordsAsync(CancellationToken stoppingToken)
        {
            try
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<PW_WarehouseContext>();
                    var printing = new PrintingDBMethods(dbContext);
                    var next = await printing.GetNextRecordAsync(null);
                    _logger.LogInformation($"{nameof(Worker)}: {(next != null ? next.F_ID : "nothing")}");
                    if (next != null)
                    {
                        var sendedResult = await SendToPrint(next);
                        if (sendedResult.Ok)
                        {
                            _logger.LogInformation($"SENDING TO PRINT  \n\r{sendedResult.Message}");
                        }
                    }
                    return next;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProcessNewRecordsAsync");
                return null;
            }
        }

        private async Task<(bool Ok, string Message)> SendToPrint(PRINTERS_QUEUE queueToPrint)
        {
            try
            {
                await using (var scope = _scopeFactory.CreateAsyncScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<PW_WarehouseContext>();
                    var printing = new PrintingDBMethods(dbContext);
                    var spooler = await printing.GetPrinterSpoolerById(queueToPrint.F_PRINT_SPOOLER_ID);

                    var result = new OutputParameter<string>();
                    var resultText = new OutputParameter<string>();
                    var returnValue = new OutputParameter<int>();
                    PW_WarehouseContextProcedures callSPs = new PW_WarehouseContextProcedures(dbContext);
                    var getTtextToSend = await callSPs.SP_TEST_PRINT_ZEBRA_EPLAsync((int)spooler.F_ID, result, resultText, returnValue);

                    if (resultText.Value.Length > 0)
                    {
                        try
                        {
                            var connection = _printerConnectionFactory.CreateConnection();
                            if ( connection != null )
                            {
                                await connection.SendAsciiAsync(resultText.Value);
                                _logger.LogWarning("Sending  to printer");
                                _logger.LogInformation(resultText.Value);
                            }
                            else
                            {
                                _logger.LogError("Failed to connect to the printer.");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "An error occurred while sending data to the printer.");
                        }
                    }

                    return (true, resultText.Value ?? "");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ProcessNewRecordsAsync");
            }

            return (false, "SIN ANALIZAR");
        }
    }
}
