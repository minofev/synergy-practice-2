using System.Text;
using WorkerApp;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

try
{
    new WorkerConsoleApp(Console.In, Console.Out, DateTime.Today.Year).Run();
}
catch (EndOfStreamException error)
{
    Console.WriteLine();
    Console.WriteLine(error.Message);
}
