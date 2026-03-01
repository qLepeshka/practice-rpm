using System;

namespace PW_1._12_MethodOverloading
{
    // Class demonstrating method overloading
    public class Calculator
    {
        // Method to add two integers
        public int Add(int a, int b)
        {
            Console.WriteLine($"Adding two integers: {a} + {b}");
            return a + b;
        }

        // Overloaded method to add three integers
        public int Add(int a, int b, int c)
        {
            Console.WriteLine($"Adding three integers: {a} + {b} + {c}");
            return a + b + c;
        }

        // Overloaded method to add two doubles
        public double Add(double a, double b)
        {
            Console.WriteLine($"Adding two doubles: {a} + {b}");
            return a + b;
        }

        // Overloaded method to concatenate two strings
        public string Add(string a, string b)
        {
            Console.WriteLine($"Concatenating two strings: \"{a}\" + \"{b}\"");
            return a + b;
        }

        // Overloaded method to add an array of integers
        public int Add(params int[] numbers)
        {
            Console.WriteLine($"Adding an array of {numbers.Length} integers");
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }

        // Overloaded method with different parameter types
        public string Add(int number, string text)
        {
            Console.WriteLine($"Combining integer and string: {number} + \"{text}\"");
            return number.ToString() + text;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.12: Method Overloading ===");
            Console.WriteLine();

            Calculator calc = new Calculator();

            // Call different overloaded methods
            int result1 = calc.Add(5, 10);
            Console.WriteLine($"Result: {result1}\n");

            int result2 = calc.Add(5, 10, 15);
            Console.WriteLine($"Result: {result2}\n");

            double result3 = calc.Add(3.5, 2.7);
            Console.WriteLine($"Result: {result3}\n");

            string result4 = calc.Add("Hello, ", "World!");
            Console.WriteLine($"Result: {result4}\n");

            int result5 = calc.Add(1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
            Console.WriteLine($"Result: {result5}\n");

            string result6 = calc.Add(42, " is the answer");
            Console.WriteLine($"Result: {result6}\n");

            Console.WriteLine("All overloaded methods have been demonstrated!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}