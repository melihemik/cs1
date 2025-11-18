using System;

class Program
{
    static void Main()
    {
        Console.Write("saat: ");
        int s = Convert.ToInt32(Console.ReadLine());
        Console.Write("saatlik ücret: ");
        double u = Convert.ToDouble(Console.ReadLine());
        double t;
        if (s >= 40) { t = (s * 2) * u; }
        else { t = s * u; }
        Console.WriteLine("tutar: " + t);
    }
}