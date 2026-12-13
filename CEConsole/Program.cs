using System.Text;

namespace CEConsole;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        using var application = new AppContextInitializer();
        new Menu(application.Repository).Run();
    }
}