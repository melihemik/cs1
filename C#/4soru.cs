using System;
class Program
{
    static void Main()
    {
        Console.Write("sayı: ");
        int s = Convert.ToInt32(Console.ReadLine());
        if (s % 2 == 0) { Console.WriteLine("çift"); }
        else { Console.WriteLine("tek"); }
    }
}