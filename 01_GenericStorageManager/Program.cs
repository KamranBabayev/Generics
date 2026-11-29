using _01_GenericStorageManager.Models;
namespace StorageManager;

internal class Program
{
    static void Main(string[] args)
    {

        // TASK 1 – StorageManager<T>

        //  Şərt:

        //• StorageManager<T> adlı generic class yaradın

        //• Daxilində List<T> tipində items adlı siyahı saxlasın

        //• AddItem(T item) metodu – siyahıya element əlavə etsin

        //• GetAll() metodu – bütün elementləri ekrana çap etsin

        //• FindByIndex(int index) metodu – həmin indeksdəki elementi qaytarsın

        //Constraint: where T : class, new()

        StorageManager<Student> storage = new StorageManager<Student>();
        storage.AddItem(new Student("Kamran Babayev"));
        storage.AddItem(new Student("Ali Ibayev"));
        storage.AddItem(new Student("Nicat Sefiyev"));

        storage.GetAll();
        Console.WriteLine();
        Student student = storage.FindByIndex(0);

        Console.WriteLine(student);

    }


}

