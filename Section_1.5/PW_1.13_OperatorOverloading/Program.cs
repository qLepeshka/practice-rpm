using System;

namespace PW_1._13_OperatorOverloading
{
    // Class representing a 1D array that supports operator overloading
    public class Array1D
    {
        private int[] elements;
        
        // Constructor
        public Array1D(int size)
        {
            elements = new int[size];
        }
        
        // Constructor with initial values
        public Array1D(int[] values)
        {
            elements = new int[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                elements[i] = values[i];
            }
        }
        
        // Property to access elements
        public int this[int index]
        {
            get 
            { 
                if (index >= 0 && index < elements.Length)
                    return elements[index];
                else
                    throw new IndexOutOfRangeException("Index out of range");
            }
            set 
            { 
                if (index >= 0 && index < elements.Length)
                    elements[index] = value;
                else
                    throw new IndexOutOfRangeException("Index out of range");
            }
        }
        
        // Property to get length
        public int Length => elements.Length;
        
        // Operator overloading: Addition (+)
        public static Array1D operator +(Array1D arr1, Array1D arr2)
        {
            int minLength = Math.Min(arr1.Length, arr2.Length);
            Array1D result = new Array1D(minLength);
            
            for (int i = 0; i < minLength; i++)
            {
                result[i] = arr1[i] + arr2[i];
            }
            
            return result;
        }
        
        // Operator overloading: Subtraction (-)
        public static Array1D operator -(Array1D arr1, Array1D arr2)
        {
            int minLength = Math.Min(arr1.Length, arr2.Length);
            Array1D result = new Array1D(minLength);
            
            for (int i = 0; i < minLength; i++)
            {
                result[i] = arr1[i] - arr2[i];
            }
            
            return result;
        }
        
        // Operator overloading: Equality (==)
        public static bool operator ==(Array1D arr1, Array1D arr2)
        {
            if (ReferenceEquals(arr1, arr2)) return true;
            if (arr1 is null || arr2 is null) return false;
            if (arr1.Length != arr2.Length) return false;
            
            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i] != arr2[i]) return false;
            }
            
            return true;
        }
        
        // Operator overloading: Inequality (!=)
        public static bool operator !=(Array1D arr1, Array1D arr2)
        {
            return !(arr1 == arr2);
        }
        
        // Operator overloading: Increment (++)
        public static Array1D operator ++(Array1D arr)
        {
            Array1D result = new Array1D(arr.Length);
            for (int i = 0; i < arr.Length; i++)
            {
                result[i] = arr[i] + 1;
            }
            return result;
        }
        
        // Operator overloading: Multiplication (*)
        public static Array1D operator *(Array1D arr, int scalar)
        {
            Array1D result = new Array1D(arr.Length);
            for (int i = 0; i < arr.Length; i++)
            {
                result[i] = arr[i] * scalar;
            }
            return result;
        }
        
        // Override ToString for easy display
        public override string ToString()
        {
            return "[" + string.Join(", ", elements) + "]";
        }
        
        // Override Equals method
        public override bool Equals(object obj)
        {
            if (obj is Array1D other)
            {
                return this == other;
            }
            return false;
        }
        
        // Override GetHashCode
        public override int GetHashCode()
        {
            int hash = 17;
            foreach (int element in elements)
            {
                hash = hash * 23 + element.GetHashCode();
            }
            return hash;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.13: Operator Overloading ===");
            Console.WriteLine();

            // Create arrays
            Array1D arr1 = new Array1D(new int[] {1, 2, 3, 4, 5});
            Array1D arr2 = new Array1D(new int[] {5, 4, 3, 2, 1});
            
            Console.WriteLine($"Array 1: {arr1}");
            Console.WriteLine($"Array 2: {arr2}");
            Console.WriteLine();

            // Test addition operator
            Array1D sum = arr1 + arr2;
            Console.WriteLine($"Sum (arr1 + arr2): {sum}");
            Console.WriteLine();

            // Test subtraction operator
            Array1D diff = arr1 - arr2;
            Console.WriteLine($"Difference (arr1 - arr2): {diff}");
            Console.WriteLine();

            // Test equality operator
            Array1D arr3 = new Array1D(new int[] {1, 2, 3, 4, 5});
            Console.WriteLine($"arr1 == arr3: {arr1 == arr3}");
            Console.WriteLine($"arr1 == arr2: {arr1 == arr2}");
            Console.WriteLine();

            // Test increment operator
            Array1D incremented = ++arr1;
            Console.WriteLine($"After incrementing arr1: {incremented}");
            Console.WriteLine($"Original arr1 after increment: {arr1}"); // Original should remain unchanged due to how we implemented
            Console.WriteLine();

            // Test multiplication operator
            Array1D multiplied = arr2 * 3;
            Console.WriteLine($"arr2 * 3: {multiplied}");
            Console.WriteLine();

            Console.WriteLine("All operator overloading demonstrations completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}