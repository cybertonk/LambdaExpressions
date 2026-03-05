using System;

namespace LambdaExercise
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Lambda Expressions Exercise ===\n");

            // 1. Ask user for two double values
            Console.Write("Enter the first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter the second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            // 2. Lambda expression that adds the numbers
            Func<double, double, double> add = (a, b) => a + b;

            // 3. Lambda expression that multiplies the numbers
            Func<double, double, double> multiply = (a, b) => a * b;

            // 4. Lambda statement that returns the smaller value
            Func<double, double, double> smaller = (a, b) =>
            {
                if (a < b)
                    return a;
                else
                    return b;
            };

            // 5. Use each lambda in Console.WriteLine
            Console.WriteLine($"\nSum: {add(num1, num2)}");
            Console.WriteLine($"Product: {multiply(num1, num2)}");
            Console.WriteLine($"Smaller value: {smaller(num1, num2)}");

            Console.WriteLine("\n=== End of Program ===");
        }
    }
}
