using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using PW_WarehouseRobots.Interfases;

namespace PW_WarehoseRobots
{
    /// <summary>
    /// Permite escribir al socket de la impresora
    /// </summary>
    public class SocketPrinterClient : IAsyncDisposable, IPrinterConnection
    {
        private readonly ILogger<SocketPrinterClient> _logger;
        private TcpClient? _tcpClient;
        private NetworkStream? _networkStream;

        public string PrinterIp { get; }
        public int PrinterPort { get; }

        public SocketPrinterClient(string printerIp, int printerPort, ILogger<SocketPrinterClient> logger)
        {
            PrinterIp = printerIp;
            PrinterPort = printerPort;
            _logger = logger;
        }

        public async Task<bool> ConnectAsync()
        {
            try
            {
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(PrinterIp, PrinterPort);
                _networkStream = _tcpClient.GetStream();

                _logger.LogInformation("Connected to printer at {Ip}:{Port}", PrinterIp, PrinterPort);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to connect to printer at {Ip}:{Port}", PrinterIp, PrinterPort);
                return false;
            }
        }

        public async Task SendAsciiAsync(string asciiData, int timeoutMilliseconds = 5000)
        {
            if (_networkStream == null)
            {
                _logger.LogError("Not connected to the printer. Call ConnectAsync first.");
                throw new InvalidOperationException("Not connected to the printer. Call ConnectAsync first.");
            }

            byte[] data = Encoding.ASCII.GetBytes(asciiData);

            // Create a CancellationTokenSource with the specified timeout
            using var cts = new CancellationTokenSource(timeoutMilliseconds);

            try
            {
                // Attempt to write asynchronously with a timeout
                await _networkStream.WriteAsync(data, 0, data.Length, cts.Token);
                _logger.LogInformation("Sent data to printer: {Data}", asciiData);
            }
            catch (OperationCanceledException)
            {
                _logger.LogError("Send operation timed out after {Timeout} ms.", timeoutMilliseconds);
                throw new TimeoutException($"Send operation timed out after {timeoutMilliseconds} ms.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while sending data to the printer.");
                throw; // Rethrow the original exception
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_networkStream != null)
            {
                await _networkStream.DisposeAsync();
            }

            if (_tcpClient != null)
            {
                _tcpClient.Close();
                _tcpClient.Dispose();
            }

            _logger.LogInformation("Disconnected from printer.");
        }
    }
}
