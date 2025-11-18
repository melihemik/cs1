using System;

class Program
{
    static void Main()
    {
        Console.Write("sayı: ");
        int sayi = Convert.ToInt32(Console.ReadLine());

        if (sayi < 0)
        {
            sayi = sayi * -1;
            Console.WriteLine("Negatif sayı mutlak değeri: " + sayi);
        }
        else
        {
            Console.WriteLine("Pozitif sayı mutlak değeri: " + sayi);
        }
    }
}