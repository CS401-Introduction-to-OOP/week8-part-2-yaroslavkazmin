using System;
using System.Resources;
using Week8;

class Program
{
    public static void Main()
    {
        //я не знав як їх розділити, тому ось перше завдання:
        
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
        
        //друге завдання:
        
        Point p1 = new Point {X = 1, Y = 2};
        Point p2 = p1;
        p2.X = 2;
        p1.Print();
        p2.Print();
        Console.WriteLine();
        
        PointRef r1 = new PointRef {X = 1, Y = 2};
        PointRef r2 = r1;
        r2.X = 3;
        r1.Print();
        r2.Print();
        Console.WriteLine();
        
        BoxingTester.Test();
        
        //третє завдання:

        var container = new DataConteiner<DataItem>();
        for (int i = 0; i < 10000; i++)
        {
            var item = new DataItem
            {
                Id = $"item-{i}",
                Payload = new byte[1024]
            };
            container.AddItem(item);
        }
        Console.WriteLine($"size before gc {container.GetTotalSize()}");
        GC.Collect();
        Console.WriteLine("GC.Collect() was called");
        Console.WriteLine($"size after gc {container.GetTotalSize()}");
    }
    
}