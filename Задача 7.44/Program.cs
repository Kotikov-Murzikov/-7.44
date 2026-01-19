
using System;
class Program
{
    static void Main()
    {
        /*Console.Write("Введите n: ");
         int n = int.Parse(Console.ReadLine());
         Console.Write("Введите p: ");
         int p = int.Parse(Console.ReadLine());*/


        int[] h = new int[20];


        for (int i = 1; i < 20; i++)
            h[i] = int.Parse(Console.ReadLine());

        int s = 0;
        for (int i = 1; i < 20; i += 2)
            s += h[i];

        





        Console.WriteLine($"{s}");
    }
}