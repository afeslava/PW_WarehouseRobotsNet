using Imectools.DBPW_Management.DbMethods;
using Imectools.PWWarehouse.Entities;
using Imectools.PWWarehouse.PWContext.Robots;
using PW_WarehoseRobots;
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
                    int newRandom = _random.Next(1, 6);
                    _logger.LogInformation($"New Random = {newRandom}");
                    if ( newRandom == 1) // Generates a random number between 1 and 5
                    {
                        await Testing(stoppingToken);
                    }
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
        /// <summary>
        /// EL único propósito de este método es crear un nuevo registro para imprimir, de una forma tan simple como buscar un registro y enviarlo a la cola de Impresión.
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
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
                var originalColor = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Red; // Choose your color
                _logger.LogInformation($"\r\n Creating a new id: {DateTimeOffset.Now}");
                Console.ForegroundColor = originalColor; // Reset color to the origina
                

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
        /// <summary>
        /// Este método busca el siguiente mensaje para envíar a imprimir y retorna el registro si lo encuentra.
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        private async Task<PRINTERS_QUEUE?> ProcessNewRecordsAsync(CancellationToken stoppingToken)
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


        private async Task<(bool Ok, string Message) > SendToPrint(PRINTERS_QUEUE queueToPrint)
        {
            try
            {
                await  using (var scope = _scopeFactory.CreateAsyncScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<PW_WarehouseContext>();
                    var printerClient = scope.ServiceProvider.GetRequiredService<SocketPrinterClient>();

                    // Pass the scoped DbContext to your PrintingDBMethods
                    var printing = new PrintingDBMethods(dbContext);
                    var spooler = await printing.GetPrinterSpoolerById(queueToPrint.F_PRINT_SPOOLER_ID);

                    // 
                    var result = new OutputParameter<string>();
                    var resultText = new OutputParameter<string>();
                    var returnValue = new OutputParameter<int>();
                    PW_WarehouseContextProcedures callSPs = new PW_WarehouseContextProcedures(dbContext);
                    var getTtextToSend = await callSPs.SP_TEST_PRINT_ZEBRA_EPLAsync((int)spooler.F_ID, result, resultText, returnValue);

                    if (resultText.Value.Length > 0)
                    {
                        try
                        {
                            if (await printerClient.ConnectAsync())
                            {
                                await printerClient.SendAsciiAsync(resultText.Value);
                                _logger.LogWarning("Sending by socket to printer");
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
                    
                    return (true, resultText.Value ?? "" );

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
