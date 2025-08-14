using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Assignment
{
    public class FixedSizeList<T>
    {
        private T[] values;
        private int count;

        public FixedSizeList(int capacity)
        {
            values = new T[capacity];
            count = 0;
        }

        public void Add(T item)
        {
            if (count == values.Length)
            {
                throw new Exception("The list is already full.");
            }

            values[count] = item;
            count++;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new Exception("Invalid index.");
            }
            return values[index];
        }
    }
}
