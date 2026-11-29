using _05_RepositoryApp;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RepositoryApp;

internal class Program
{
    static void Main(string[] args)
    {

        // TASK 5 – Repository<T>

        // Şərt:

        //• Repository<T> adlı generic class yaradın

        //• List<T> tipində data adlı siyahı saxlasın

        //• Add(T item) metodu – element əlavə etsin

        //• RemoveAt(int index) metodu – indeksə görə elementi silsin

        //• Count() metodu – siyahıdakı element sayını qaytarsın

        //Constraint: where T : class, new ()

        Repository<Student> repo = new Repository<Student>();
        repo.Add(new Student("Kamran"));
        repo.Add(new Student("Kenan"));
        repo.Add(new Student("Kamal"));

        Console.WriteLine("Count:"+repo.Count());

        repo.RemoveAt(1);

        Console.WriteLine("Count:" + repo.Count());


    }
}