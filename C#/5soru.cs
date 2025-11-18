using System;
class Program
{
    static void Main()
    {
        Console.Write("not");
        int p = Convert.ToInt32(Console.ReadLine());
        if (p >= 85 && p <= 100) { Console.WriteLine("aşırı iyi"); }
        else if (p >= 65 && p <= 84) { Console.WriteLine("iyi"); }
        else if (p >= 50 && p <= 64) { Console.WriteLine("orta"); }
        else if (p >= 0 && p <= 49) { Console.WriteLine("başarısız"); }
        else { Console.WriteLine("0-100 arası!"); }
    }
}