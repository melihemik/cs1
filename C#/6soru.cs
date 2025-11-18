using System;

class Program
{
    static void Main()
    {
        Console.Write("sayi ");
        int s = Convert.ToInt32(Console.ReadLine());
        if (s % 4 == 0) { Console.WriteLine("bölünüyor"); }
        else { Console.WriteLine("bölünmüyor"); }
    }
}