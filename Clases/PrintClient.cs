using PW_WarehouseRobots.Interfases;
public class PrinterClient : IPrinterClient
{
    private readonly IPrinterConnection _connection;

    public PrinterClient(IPrinterConnection connection)
    {
        _connection = connection;
    }

    public async Task<bool> ConnectAsync()
    {
        return await _connection.ConnectAsync();
    }

    public async Task SendAsciiAsync(string data)
    {
        await _connection.SendAsciiAsync(data);
    }
}