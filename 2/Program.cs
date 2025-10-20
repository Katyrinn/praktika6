using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.WriteLine("Сколько строк? (1-10)");
                int u;
                while (!int.TryParse(Console.ReadLine(), out u) || u < 1 || u > 10)
                {
                    Console.WriteLine("Только от 1 до 10:");
                }
                int[][] intsi = new int[u][];
                for (int i = 0; i < u; i++)
                {
                    Console.WriteLine($"Размер строки {i + 1}: (1-10)");
                    int p;
                    while (!int.TryParse(Console.ReadLine(), out p) || p < 1 || p > 10)
                    {
                        Console.WriteLine("Только от 1 до 10:");
                    }
                    intsi[i] = new int[p];
                }
                Console.WriteLine("Заполняем массив:");
                for (int i = 0; i < intsi.Length; i++)
                {
                    for (int j = 0; j < intsi[i].Length; j++)
                    {
                        Console.Write($"Число [{i + 1},{j + 1}]: ");
                        while (!int.TryParse(Console.ReadLine(), out intsi[i][j]) || intsi[i][j] < 1 || intsi[i][j] > 100)
                        {
                            Console.WriteLine("Только от 1 до 100:");
                        }
                    }
                }
                Console.WriteLine("Ваш массив:");
                for (int i = 0; i < intsi.Length; i++)
                {
                    for (int j = 0; j < intsi[i].Length; j++)
                    {
                        Console.Write(intsi[i][j] + "\t");
                    }
                    Console.WriteLine();
                }
                int minNumber = intsi[0][0];
                int ctolb = 0;
                int ctroka = 0;
                for (int i = 0; i < intsi.Length; i++)
                {
                    for (int j = 0; j < intsi[i].Length; j++)
                    {
                        if (intsi[i][j] < minNumber)
                        {
                            minNumber = intsi[i][j];
                            ctolb = j;
                            ctroka = i;
                        }
                    }
                }
                Console.WriteLine($"Минимум: {minNumber}");
                Console.WriteLine($"Строка: {ctroka + 1}, Столбец: {ctolb + 1}");

            }
        }
    }
}
