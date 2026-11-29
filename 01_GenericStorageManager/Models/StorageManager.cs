namespace _01_GenericStorageManager.Models
{
    internal class StorageManager<T>
        where T : class, new()
    {
        List<T> items = new List<T>();

        public void AddItem(T item)
        {

            items.Add(item);
        }

       
        public void GetAll()
        {
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
        }
        public T FindByIndex(int index)
        {
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Bele bir index movcud deyil!");
                return null!;
            }

            return items[index];
        }
    }
}
