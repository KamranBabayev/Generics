using System;
using System.Collections.Generic;
using System.Text;

namespace _02_GenericCalculator
{
    internal class Calculator<T>
        where T:struct
    {

        public T Add(T a,T b)
        {
            dynamic x = a;
            dynamic y = b;

            return x + y;
        }

        public T Multiply(T a, T b)
        {
            dynamic x = a;
            dynamic y = b;

            return x *y;
        }


    }
}
