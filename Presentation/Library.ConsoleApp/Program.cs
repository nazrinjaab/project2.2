namespace Library.ConsoleApp;

internal class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        ManagementApplication app = new ManagementApplication();
        app.Run();

       
    }
}

