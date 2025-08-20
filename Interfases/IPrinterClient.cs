
namespace PW_WarehouseRobots.Interfases;
/// <summary>
/// Client for printer
/// </summary>
public interface IPrinterClient
{
    Task<bool> ConnectAsync();
    Task SendAsciiAsync(string data);
}