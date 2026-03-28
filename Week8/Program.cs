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
    }
    
}