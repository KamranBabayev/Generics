using _04_GenericPrinterApp;
using System.Data;

namespace GenericPrinter;

internal class Program
{
    static void Main(string[] args)
    {

        // TASK 4 – GenericPrinter<T>

        // Şərt:

        //• GenericPrinter<T> adlı generic class yaradın

        //• PrintItem(T item) metodu – bir elementi ekrana yazsın

        //• PrintList(List<T> items) metodu – siyahını sətir-sətir çap etsin

        //• Bu class həm class, həm də struct tiplər üçün işləyə bilsin

        //Constraint: constraint istifadə etməyin


        GenericPrinter<int> printer = new GenericPrinter<int>();
        printer.PrintItem(35);

        List<int> numbers = new List<int>() { 10, 20, 34, 21, 40 };
        printer.PrintList(numbers);

    }
}