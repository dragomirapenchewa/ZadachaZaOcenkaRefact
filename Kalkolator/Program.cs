using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kalkolator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the numbers separated by spaces:");
            int[] numbers = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            int countofzeros = Calkolator(numbers, numbers.Length);
            Console.WriteLine($"The count of zeros is: {countofzeros}" );
        }
        static int Calkolator(int[] firstnum, int length)
        {
            int result = 0;
            for (int i = 0; i < length; i++)
            {
                if (firstnum[i] != 0)
                {
                    result ++;
                }
            }
            return result;
        }
    }
}
