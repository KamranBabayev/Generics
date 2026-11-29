using _03_DataComparerApp;

namespace DataComparer;

internal class Program
{
    static void Main(string[] args)
    {

        //TASK 3 – DataComparer<T>

        //Şərt:

        //• DataComparer<T> adlı generic class yaradın

        //• FindMax(T a, T b) metodu – iki dəyərdən böyüyünü tapsın

        //• FindMin(T a, T b) metodu – iki dəyərdən kiçiyini tapsın

        //Constraint: where T : IComparable<T>

        Console.WriteLine($"a ni daxil edin:");
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine($"b ni daxil edin:");
        int b = int.Parse(Console.ReadLine());
       
        DataComparer<int> data = new DataComparer<int>();
        data.FindMax(a,b);
        data.FindMin(a,b);
        data.Print(a,b);
    }
}