using System;

class Program
{
    static void Main()
    {
        Console.Write("x: ");
        int x = Convert.ToInt32(Console.ReadLine());

        Console.Write("y: ");
        int y = Convert.ToInt32(Console.ReadLine());
        if (x % y == 0) { Console.WriteLine("bölünüyor"); }
        else { Console.WriteLine("bölünmüyor"); }
    }
}