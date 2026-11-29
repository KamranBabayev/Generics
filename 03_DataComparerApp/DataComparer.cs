

namespace _03_DataComparerApp
{
    internal class DataComparer<T> where T : IComparable<T>
    {
        
        public T FindMax(T a, T b)
        {
            if (a.CompareTo(b) > 0)

                return a;
            return b;

        }

        public T FindMin(T a,T b)
        {
            if (a.CompareTo(b) < 0)
                return a;
            return b;

        }

        public void Print(T a, T b)
        {
            Console.WriteLine($"Max:{FindMax(a,b)}");
            Console.WriteLine($"Min:{FindMin(a,b)}");
        }

    }
}
