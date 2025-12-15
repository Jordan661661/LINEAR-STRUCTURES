using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINEAR_STRUCTURES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5, 10, 15, 20, 25 };
            Console.Write("Enter a number to search: ");
            int value = int.Parse(Console.ReadLine());
            bool found = SearchNumber(numbers, value);
            if (found)
                Console.WriteLine("The number was found in the array.");
            else
                Console.WriteLine("The number was not found in the array.");
        }


        static bool SearchNumber(int[] array, int value)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == value)
                    return true;
            }
            return false;
        }
    }
}