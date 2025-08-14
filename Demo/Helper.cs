using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    public static class Helper<T> where T : IComparable<T>
    {
        public static void Swap(ref T X,ref T Y)
        {
            T temp = X;
            X = Y;
            Y = temp;
        }

        public static int LinearSearch(T[] numbers, T value, IEqualityComparer<T> equalityComparer)
        {
            if (numbers.Length > 0 && value != null)
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (equalityComparer.Equals(numbers[i], value))
                        return i;
                }
                return -1;
            }
            return -1;
        }

        public static void BubbleSort(T[] array)  
        {
            if (array is not null)
            {
                for (int i = 0; i < array.Length ; i++)
                {
                    for (int j = 0; j < array.Length - i - 1; j++)
                    {
                        if (array[j].CompareTo(array[j + 1]) > 0)
                            Swap(ref array[j],ref array[j + 1]);
                    }
                }
            }
        }
    }
}
