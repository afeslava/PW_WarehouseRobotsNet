using PW_WarehoseRobots;
using PW_WarehouseRobots.Interfases;

namespace PW_WarehouseRobots.Clases
{
    public class PrinterConnectionFactory : IPrinterConnectionFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PrinterConnectionFactory> _logger;

        public PrinterConnectionFactory(IServiceProvider serviceProvider, IConfiguration configuration, ILogger<PrinterConnectionFactory> logger)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
            _logger = logger;
        }

        public IPrinterConnection CreateConnection()
        {
            var connectionType = _configuration["PrinterSettings:ConnectionType"];
            return connectionType switch
            {
                "Socket" => CreateSocketConnection(),
                "USB" => CreateUsbConnection(),
                _ => throw new InvalidOperationException("Unsupported connection type")
            };
        }

        private IPrinterConnection CreateSocketConnection()
        {
            var printerIp = _configuration["PrinterSettings:Socket:IpAddress"];
            var printerPort = int.Parse(_configuration["PrinterSettings:Socket:Port"]);
            var socketLogger = _serviceProvider.GetRequiredService<ILogger<SocketPrinterClient>>();
            return new SocketPrinterClient(printerIp, printerPort, socketLogger);
        }

        private IPrinterConnection CreateUsbConnection()
        {
            var portName = _configuration["PrinterSettings:USB:PrinterName"];
            var usbLogger = _serviceProvider.GetRequiredService<ILogger<UsbPrinterConnection>>();
            return new UsbPrinterConnection(portName, usbLogger);
        }
    }
}
