using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public class Helper
    {
        public static void Reverse<T>(T[] array)
        {
            for (int i = array.Length - 1; i > -1; i--)
            {
                Console.Write($"{array[i]}, ");
            }
            Console.WriteLine();
        }

        public static int[] GetEvenNumbers(int[] numbers)
        {
            int index = 0;
            int count = 0;

            foreach (var number in numbers)
            {
                if(number % 2 == 0)
                {   
                    count++;
                }
            }

            int[] evenNumbers = new int[count];

            foreach (var number in numbers)
            {
                if (number % 2 == 0)
                {
                    evenNumbers[index] = number;
                    index++;
                }
            }

            return evenNumbers;
        }
    }
}
