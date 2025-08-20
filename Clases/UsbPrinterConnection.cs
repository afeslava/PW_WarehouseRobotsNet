using PW_WarehoseRobots;
using PW_WarehouseRobots.Interfases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PW_WarehouseRobots.Clases
{
    public class UsbPrinterConnection : IPrinterConnection
    {
        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool OpenPrinter(string printerName, out IntPtr phPrinter, IntPtr pDefault);

        [DllImport("winspool.drv", SetLastError = true)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", SetLastError = true)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, int level, [In] ref DOCINFOA pDocInfo);

        [DllImport("winspool.drv", SetLastError = true)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.drv", SetLastError = true)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

        [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern bool ReadPrinter(
                IntPtr hPrinter,
                [Out] byte[] buffer,
                int bufferSize,
                out int bytesRead);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct DOCINFOA
        {
            [MarshalAs(UnmanagedType.LPStr)]
            public string pDocName;
            [MarshalAs(UnmanagedType.LPStr)]
            public string pOutputFile;
            [MarshalAs(UnmanagedType.LPStr)]
            public string pDataType;
        }


        private readonly ILogger<UsbPrinterConnection> _logger;

        public string UsbPrinterName { get; }

        public UsbPrinterConnection(string usbPrinterName, ILogger<UsbPrinterConnection> logger)
        {
            UsbPrinterName = usbPrinterName;
            _logger = logger;
        }
        public Task<bool> ConnectAsync()
        {
            return Task.FromResult(true);
        }

        async Task IPrinterConnection.SendAsciiAsync(string rawCommand, int timeoutMilliseconds)
        {
            var printerName = UsbPrinterName;
            IntPtr hPrinter;
            if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
            {
                Console.WriteLine("Failed to open printer.");
                return;
            }

            try
            {
                DOCINFOA docInfo = new DOCINFOA
                {
                    pDocName = "Raw Data Print",
                    pOutputFile = null,
                    pDataType = "RAW"
                };

                if (!StartDocPrinter(hPrinter, 1, ref docInfo))
                {
                    Console.WriteLine("Failed to start print job.");
                    return;
                }

                IntPtr pBytes = Marshal.StringToHGlobalAnsi(rawCommand);
                int dwWritten;

                try
                {
                    if (!WritePrinter(hPrinter, pBytes, rawCommand.Length, out dwWritten))
                    {
                        Console.WriteLine("Failed to write to printer.");
                    }
                    else
                    {
                        Console.WriteLine("Command sent successfully.");
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(pBytes);
                    EndDocPrinter(hPrinter);
                }
            }
            finally
            {
                ClosePrinter(hPrinter);
            }
        }
    }
}
