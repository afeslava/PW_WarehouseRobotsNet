using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PW_WarehouseRobots.Interfases
{
    public interface IPrinterConnection
    {
        Task<bool> ConnectAsync();
        Task SendAsciiAsync(string data, int timeoutMilliseconds = 5000);
    }
}
