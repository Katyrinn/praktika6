using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] tryla = new int[,]
     {
        {4,8,9,7 },
        {6,7,3,2 },
        { 5,6,4,0}
      };
            int[,] transposed = new int[tryla.GetLength(1), tryla.GetLength(0)];

            for (int i = 0; i < tryla.GetLength(0); i++)
            {
                for (int j = 0; j < tryla.GetLength(1); j++)
                {
                    transposed[j, i] = tryla[i, j];
                }

            }
            Console.WriteLine("Обычный массив");
            for (int i = 0; i < tryla.GetLength(0); i++)
            {
                for (int j = 0; j < tryla.GetLength(1); j++)
                {
                    Console.Write(tryla[i, j] + "\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine("Tранспонированный массив");
            for (int i = 0; i < transposed.GetLength(0); i++)
            {
                for (int j = 0; j < transposed.GetLength(1); j++)
                {
                    Console.Write(transposed[i, j] + "\t");
                }
                Console.WriteLine();
            }

        }
    }
}
