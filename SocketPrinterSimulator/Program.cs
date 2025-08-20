using Microsoft.Extensions.Configuration;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;


namespace PrinterSimulator
{
    /// <summary>
    /// Simulador de una impresora ethernet
    /// </summary>
    class Program
    {
        private static string _ipAddress;
        private static int _port;

        static async Task Main(string[] args)
        {
            // Load configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Retrieve configuration values
            _ipAddress = configuration["PrinterSettings:IpAddress"];
            _port = int.Parse(configuration["PrinterSettings:Port"]);

            Console.WriteLine("Printer Simulator starting...");
            Console.WriteLine($"Listening on IP {_ipAddress} and Port {_port}...");

            // Initialize and start the listener
            var listener = new TcpListener(IPAddress.Parse(_ipAddress), _port);
            listener.Start();

            Console.WriteLine("Printer Simulator is now running and waiting for connections...");

            while (true)
            {
                // Accept a client connection asynchronously
                using var client = await listener.AcceptTcpClientAsync();
                Console.WriteLine("Connected to client.");

                // Get the network stream to read data from the client
                using var networkStream = client.GetStream();

                // Read data asynchronously
                byte[] buffer = new byte[1024];
                int bytesRead = await networkStream.ReadAsync(buffer, 0, buffer.Length);

                if (bytesRead > 0)
                {
                    // Decode the ASCII data received
                    string receivedData = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    Console.WriteLine("Received data from client:");
                    Console.WriteLine(receivedData);
                }
                else
                {
                    Console.WriteLine("No data received.");
                }

                Console.WriteLine("Connection closed.\n");
            }
        }
    }
}
