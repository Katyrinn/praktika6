using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите количество строк:");
            int ctr;
            while (!int.TryParse(Console.ReadLine(), out ctr))
            {
                Console.WriteLine("Ошибка! Введите целое число:");
            }
            Console.WriteLine("Введите количество столбцов:");
            int stlb;
            while (!int.TryParse(Console.ReadLine(), out stlb))
            {
                Console.WriteLine("Ошибка! Введите целое число:");
            }
            double[,] doudou = new double[ctr, stlb];
            Console.WriteLine("Заполните массив числами:");
            for (int i = 0; i < ctr; i++)
            {
                Console.WriteLine($"    Строка {i + 1}    ");
                for (int j = 0; j < stlb; j++)
                {
                    Console.Write($"Число [{i + 1},{j + 1}]: ");
                    double trtr;
                    while (!double.TryParse(Console.ReadLine(), out trtr))
                    {
                        Console.WriteLine("Ошибка! Введите дробное число:");
                    }
                    doudou[i, j] = trtr;
                }
            }
            Console.WriteLine("\nВаш массив:");
            for (int i = 0; i < ctr; i++)
            {
                for (int j = 0; j < stlb; j++)
                {
                    Console.Write(doudou[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine("\nСуммы по строкам:");
            for (int i = 0; i < ctr; i++)
            {
                double summm = 0;
                for (int j = 0; j < stlb; j++)
                {
                    summm += doudou[i, j];
                }
                Console.WriteLine($"Строка {i + 1}: {summm}");
            }

        }
    }
}
