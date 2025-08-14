using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public class Range<T> where T : IComparable<T>
    {
        public T Max { get; set; }

        public T Min { get; set; }

        public Range(T min, T max) 
        {
            if (min.CompareTo(max) > 0)
                Console.WriteLine("Min Can't Be Greater Than Max.");
            else
            {
                Max = max;
                Min = min;
            }        
        }

        public bool isInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public T Length()
        {
            return (dynamic)Max - (dynamic)Min;
        }

        public override string ToString()
        {
            return $"Range From {Min}, to {Max}.";
        }
    }
}
