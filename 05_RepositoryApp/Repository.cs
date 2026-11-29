using System;
using System.Collections.Generic;
using System.Text;

namespace _05_RepositoryApp
{
    internal class Repository<T>where T: class,new()
    {
        public List<T> data = new List<T>();

        public void Add(T item)
        {
            data.Add(item);
        }

        public void RemoveAt(int index)
        {
            data.RemoveAt(index);
        }

        public int Count()
        {
            return data.Count;
        }
    }
}
