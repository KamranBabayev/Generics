using _02_GenericCalculator;

namespace Calculator;

internal class Program
{
    static void Main(string[] args)
    {
        //TASK 2 – Calculator<T>

        //Şərt:

        //• Calculator<T> adlı generic class yaradın

        //• Yalnız rəqəmsal tiplərlə(int, double, float) işləsin

        //• Add(T a, T b) metodu – iki ədədi toplasın

        //• Multiply(T a, T b) metodu – iki ədədi hasil etsin

        //Constraint: where T : struct

            Calculator<int> calc = new Calculator<int>();
            Console.WriteLine(calc.Add(3, 4));

            Calculator<double> calc1 = new Calculator<double>();
            Console.WriteLine(calc1.Add(3.4, 4.6));

            Calculator<float> calc2 = new Calculator<float>();
            Console.WriteLine(calc2.Add(3.5f, 4.5f));
      
    }
}