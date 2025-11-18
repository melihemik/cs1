using System;

class Program
{
    static void Main()
    {
        Console.Write("santigrat");
        double c = Convert.ToDouble(Console.ReadLine());
        double f = (c * 1.8) + 32; 
        Console.WriteLine(f);
    }
}