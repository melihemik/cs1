using System;

class Program
{
    static void Main()
    {
        Console.Write("sayı ");
        int s = Convert.ToInt32(Console.ReadLine());
        if (s % 3 == 0 && s % 5 == 0) { Console.WriteLine("bölünüyor"); }
        else { Console.WriteLine("bölünmüyor"); }
    }
}