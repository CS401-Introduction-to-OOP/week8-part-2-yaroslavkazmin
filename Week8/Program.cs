using System;
using System.Resources;
using Week8;

class Program
{
    public static void Main()
    {
        var file = new FileResource("report.txt");
        var network = new NetworkResource("api.company.local.txt");
        var manager = new ResourceManager<Resource>();
        manager.Add(file);
        manager.Add(network);
        
        manager.OpenAll();
        manager.CloseAll();
        
        using (var tempRes = new FileResource("report.txt"))
        {
            tempRes.Open();
        }
        Console.WriteLine("Done!");
    }
    
}