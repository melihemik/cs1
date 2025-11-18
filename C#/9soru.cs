using System;

class Program
{
    static void Main()
    {
        Console.Write("maaş: ");
        double maas = Convert.ToDouble(Console.ReadLine());
        Console.Write("çocuk sayısı ");
        int cocuk = Convert.ToInt32(Console.ReadLine());
        double ekUcret = 0;
        if (cocuk == 1) { ekUcret = maas * 0.05; }
        else if (cocuk == 2) { ekUcret = maas * 0.10; }
        else if (cocuk >= 3) { ekUcret = maas * 0.15; }
        double toplamMaas = maas + ekUcret;
        Console.WriteLine("maas: " + toplamMaas);
    }
}