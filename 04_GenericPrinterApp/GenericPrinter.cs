using System;
using System.Collections.Generic;
using System.Text;

namespace _04_GenericPrinterApp
{
    internal class GenericPrinter<T>
    {
        public void PrintItem(T item)
        {
            Console.WriteLine(item);
        }

        public void PrintList(List<T> items)
        {
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
        }
    }
}
