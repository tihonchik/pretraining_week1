using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

public class Program
{
    static async Task Main()
    {
        string result1 = ProcessData("file1");
        Console.WriteLine(result1);
        string result2 = ProcessData("file2");
        Console.WriteLine(result2);
        string result3 = ProcessData("file3");
        Console.WriteLine(result3);

        Console.WriteLine("Press any key to async part of task");
        Console.ReadKey();

        Task<string> result4 = ProcessDataAsync("file4");
        Task<string> result5 = ProcessDataAsync("file5");
        Task<string> result6 = ProcessDataAsync("file6");

        Console.WriteLine(await result4);
        Console.WriteLine(await result5);
        Console.WriteLine(await result6);
        Console.WriteLine("Press any key to finish program");
        Console.ReadKey();
    }

    static string ProcessData(string dataName)
    {
        Thread.Sleep(3000);
        return $"Processing {dataName} completed in 3 seconds";
    }

    static async Task<string> ProcessDataAsync(string dataName)
    {
        await Task.Delay(3000);
        return $"Processing {dataName} completed in 3 seconds";
    }

}