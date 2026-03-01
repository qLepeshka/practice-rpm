using System;

namespace PW_1._19_ParameterizedClasses
{
    // Generic Matrix class that can work with any type T
    public class Matrix<T>
    {
        private T[,] matrix;
        private int rows;
        private int cols;

        // Constructor
        public Matrix(int rows, int cols)
        {
            this.rows = rows;
            this.cols = cols;
            matrix = new T[rows, cols];
        }

        // Indexer to access elements
        public T this[int row, int col]
        {
            get
            {
                ValidateIndices(row, col);
                return matrix[row, col];
            }
            set
            {
                ValidateIndices(row, col);
                matrix[row, col] = value;
            }
        }

        // Property to get dimensions
        public int Rows => rows;
        public int Cols => cols;

        // Method to validate indices
        private void ValidateIndices(int row, int col)
        {
            if (row < 0 || row >= rows)
                throw new ArgumentOutOfRangeException(nameof(row), $"Row index must be between 0 and {rows - 1}");
            if (col < 0 || col >= cols)
                throw new ArgumentOutOfRangeException(nameof(col), $"Column index must be between 0 and {cols - 1}");
        }

        // Method to initialize matrix with a value
        public void Fill(T value)
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = value;
                }
            }
        }

        // Method to copy another matrix
        public void CopyFrom(Matrix<T> other)
        {
            if (other.rows != rows || other.cols != cols)
                throw new ArgumentException("Matrix dimensions must match");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = other[i, j];
                }
            }
        }

        // Method to transpose the matrix (for square matrices)
        public Matrix<T> Transpose()
        {
            Matrix<T> transposed = new Matrix<T>(cols, rows);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    transposed[j, i] = matrix[i, j];
                }
            }
            return transposed;
        }

        // Method to print the matrix
        public override string ToString()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(matrix[i, j]?.ToString() ?? "null");
                    if (j < cols - 1) sb.Append("\t");
                }
                if (i < rows - 1) sb.AppendLine();
            }
            return sb.ToString();
        }
    }

    // Generic Pair class to demonstrate generics with multiple type parameters
    public class Pair<T, U>
    {
        public T First { get; set; }
        public U Second { get; set; }

        public Pair(T first, U second)
        {
            First = first;
            Second = second;
        }

        public override string ToString()
        {
            return $"({First}, {Second})";
        }
    }

    // Generic Stack class
    public class GenericStack<T>
    {
        private T[] items;
        private int top;
        private int capacity;

        public GenericStack(int initialCapacity = 10)
        {
            capacity = initialCapacity;
            items = new T[capacity];
            top = -1;
        }

        public int Count => top + 1;
        public bool IsEmpty => top == -1;

        public void Push(T item)
        {
            if (top + 1 >= capacity)
            {
                // Resize the array
                capacity *= 2;
                T[] newItems = new T[capacity];
                Array.Copy(items, newItems, items.Length);
                items = newItems;
            }
            items[++top] = item;
        }

        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            T item = items[top--];
            return item;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty");

            return items[top];
        }

        public void Clear()
        {
            top = -1;
        }

        public override string ToString()
        {
            if (IsEmpty)
                return "Stack is empty";

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append("Stack: ");
            for (int i = 0; i <= top; i++)
            {
                sb.Append(items[i]?.ToString());
                if (i < top) sb.Append(", ");
            }
            return sb.ToString();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.19: Parameterized Classes (Generics) ===");
            Console.WriteLine();

            // Demonstrate Matrix with integers
            Console.WriteLine("--- Integer Matrix ---");
            Matrix<int> intMatrix = new Matrix<int>(3, 3);
            intMatrix.Fill(0);

            // Set some values
            intMatrix[0, 0] = 1;
            intMatrix[0, 1] = 2;
            intMatrix[0, 2] = 3;
            intMatrix[1, 0] = 4;
            intMatrix[1, 1] = 5;
            intMatrix[1, 2] = 6;
            intMatrix[2, 0] = 7;
            intMatrix[2, 1] = 8;
            intMatrix[2, 2] = 9;

            Console.WriteLine("Original integer matrix:");
            Console.WriteLine(intMatrix);
            Console.WriteLine();

            Matrix<int> transposedIntMatrix = intMatrix.Transpose();
            Console.WriteLine("Transposed integer matrix:");
            Console.WriteLine(transposedIntMatrix);
            Console.WriteLine();

            // Demonstrate Matrix with strings
            Console.WriteLine("--- String Matrix ---");
            Matrix<string> stringMatrix = new Matrix<string>(2, 3);
            stringMatrix[0, 0] = "Hello";
            stringMatrix[0, 1] = "World";
            stringMatrix[0, 2] = "!";
            stringMatrix[1, 0] = "Generic";
            stringMatrix[1, 1] = "Programming";
            stringMatrix[1, 2] = "Rocks";

            Console.WriteLine("String matrix:");
            Console.WriteLine(stringMatrix);
            Console.WriteLine();

            // Demonstrate Matrix with doubles
            Console.WriteLine("--- Double Matrix ---");
            Matrix<double> doubleMatrix = new Matrix<double>(2, 2);
            doubleMatrix[0, 0] = 1.5;
            doubleMatrix[0, 1] = 2.7;
            doubleMatrix[1, 0] = 3.14;
            doubleMatrix[1, 1] = 2.71;

            Console.WriteLine("Double matrix:");
            Console.WriteLine(doubleMatrix);
            Console.WriteLine();

            // Demonstrate Pair class with different types
            Console.WriteLine("--- Pair Class ---");
            Pair<string, int> nameAge = new Pair<string, int>("Alice", 25);
            Pair<double, char> coordinate = new Pair<double, char>(3.14, 'X');
            Pair<bool, string> statusMessage = new Pair<bool, string>(true, "Success");

            Console.WriteLine($"Name-Age pair: {nameAge}");
            Console.WriteLine($"Coordinate pair: {coordinate}");
            Console.WriteLine($"Status-Message pair: {statusMessage}");
            Console.WriteLine();

            // Demonstrate Generic Stack
            Console.WriteLine("--- Generic Stack ---");
            GenericStack<string> stringStack = new GenericStack<string>();
            stringStack.Push("First");
            stringStack.Push("Second");
            stringStack.Push("Third");

            Console.WriteLine($"Stack after pushing 3 items: {stringStack}");
            Console.WriteLine($"Peek: {stringStack.Peek()}");
            Console.WriteLine($"Pop: {stringStack.Pop()}");
            Console.WriteLine($"Stack after popping: {stringStack}");
            Console.WriteLine();

            // Demonstrate stack with integers
            GenericStack<int> intStack = new GenericStack<int>();
            for (int i = 1; i <= 5; i++)
            {
                intStack.Push(i * 10);
            }
            Console.WriteLine($"Integer stack: {intStack}");

            Console.WriteLine("Popping all items from integer stack:");
            while (!intStack.IsEmpty)
            {
                Console.WriteLine($"Popped: {intStack.Pop()}");
            }
            Console.WriteLine($"Is integer stack empty? {intStack.IsEmpty}");

            Console.WriteLine("\nParameterized classes (generics) demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}