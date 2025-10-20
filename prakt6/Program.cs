using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt6
{ //ЗАДАНИЕ 1
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите количество строк:");
            int size;
            while (!int.TryParse(Console.ReadLine(), out size))
            {
                Console.WriteLine("Ошибка! Введите число:");
            }
            int[][] zyb = new int[size][];
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Введите размер строки {i}:");
                int rur;
                while (!int.TryParse(Console.ReadLine(), out rur))
                {
                    Console.WriteLine("Ошибка! Введите число:");
                }
                zyb[i] = new int[rur];
            }
            int count = 0;
            for (int i = 0; i < zyb.Length; i++)
            {
                Console.WriteLine($"Заполняем строку {i}:");
                for (int j = 0; j < zyb[i].Length; j++)
                {
                    Console.Write($"Элемент [{i},{j}]: ");
                    int tyr;
                    while (!int.TryParse(Console.ReadLine(), out tyr)) { }
                    zyb[i][j] = tyr;
                }
            }
            Console.WriteLine("Результат:");
            for (int i = 0; i < zyb.Length; i++)
            {
                for (int j = 0; j < zyb[i].Length; j++)
                {
                    if (zyb[i][j] % 2 == 0)
                    {
                        Console.Write(zyb[i][j] + "\t");
                        count++;
                    }
                    else
                    {
                        Console.Write(zyb[i][j] + "\t");
                    }
                }
                Console.WriteLine();
            }

        }
    }
}
