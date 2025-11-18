using System;

class Program
{
    static void Main()
    {
        Console.Write("a değerini giriniz: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("b değerini giriniz: ");
        double b = Convert.ToDouble(Console.ReadLine());
        Console.Write("c değerini giriniz: ");
        double c = Convert.ToDouble(Console.ReadLine());
        double delta = (b * b) - (4 * a * c);
        if (delta > 0)
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a); 
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a); 
            Console.WriteLine("iki kök var: " + x1 + " ve " + x2);
        }
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            Console.WriteLine("tek kök var: " + x);
        }
        else { Console.WriteLine("reel kök yoktur."); }
    }
}