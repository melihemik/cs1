using System;
class Program
{
    static void Main()
    {
        Console.Write("fiyat");
        double f = Convert.ToDouble(Console.ReadLine());
        double t = f * 1.18;
        Console.WriteLine(t);
    }
}