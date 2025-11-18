using System;
class Program
{
    static void Main()
    {
        Console.Write("sıcaklık: ");
        int s = Convert.ToInt32(Console.ReadLine());

        if (s <= 0)
        {
            Console.WriteLine("katı");
        }
        else if (s >= 100)
        {
            Console.WriteLine("gaz");
        }
        else
        {
            Console.WriteLine("sıvı");
        }
    }
}