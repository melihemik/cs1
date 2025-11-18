using System;
class Program
{
    static void Main()
    {
        Console.Write("1sayi");
        double s1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("2sayi ");
        double s2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("3sayi");
        double s3 = Convert.ToDouble(Console.ReadLine());
        double o = (s1 + s2 + s3) / 3;
        Console.WriteLine(o);
    }
}