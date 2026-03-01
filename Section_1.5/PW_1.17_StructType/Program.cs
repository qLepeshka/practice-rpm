using System;

namespace PW_1._17_StructType
{
    // Define a struct (value type)
    public struct Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"Point({X}, {Y})";
        }

        public double DistanceFromOrigin()
        {
            return Math.Sqrt(X * X + Y * Y);
        }
    }

    // Define another struct
    public struct Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public double GPA { get; set; }

        public Student(int id, string name, int age, double gpa)
        {
            Id = id;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Age = age;
            GPA = gpa;
        }

        public override string ToString()
        {
            return $"Student[Id={Id}, Name={Name}, Age={Age}, GPA={GPA}]";
        }
    }

    // Class to demonstrate differences between class and struct
    public class PersonClass
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public PersonClass(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return $"PersonClass[Name={Name}, Age={Age}]";
        }
    }

    // Struct to demonstrate nullable types
    public struct GameScore
    {
        public string PlayerName { get; set; }
        public int? Score { get; set; } // Nullable integer

        public GameScore(string playerName, int? score)
        {
            PlayerName = playerName;
            Score = score;
        }

        public override string ToString()
        {
            return $"GameScore[Player={PlayerName}, Score={(Score.HasValue ? Score.Value.ToString() : "Not Set")}]";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.17: Working with Struct Data Type ===");
            Console.WriteLine();

            // Demonstrate struct usage
            Console.WriteLine("--- Struct Usage ---");
            Point p1 = new Point(3.0, 4.0);
            Point p2 = p1; // Copy by value (not reference)

            Console.WriteLine($"Original point p1: {p1}");
            Console.WriteLine($"Copied point p2: {p2}");
            Console.WriteLine($"Distance of p1 from origin: {p1.DistanceFromOrigin():F2}");

            // Modify p2 - this won't affect p1
            p2.X = 10.0;
            Console.WriteLine($"After modifying p2.X to 10.0:");
            Console.WriteLine($"p1: {p1}, p2: {p2}");
            Console.WriteLine();

            // Demonstrate struct with more complex data
            Console.WriteLine("--- Student Struct ---");
            Student student1 = new Student(1, "Alice", 20, 3.8);
            Student student2 = student1; // Copy by value

            Console.WriteLine($"Original student1: {student1}");
            Console.WriteLine($"Copied student2: {student2}");

            // Modify student2 - this won't affect student1
            student2.Name = "Bob";
            student2.GPA = 3.9;
            Console.WriteLine($"After modifying student2:");
            Console.WriteLine($"student1: {student1}");
            Console.WriteLine($"student2: {student2}");
            Console.WriteLine();

            // Demonstrate difference between class and struct
            Console.WriteLine("--- Class vs Struct Difference ---");
            PersonClass person1 = new PersonClass("John", 25);
            PersonClass person2 = person1; // Copy by reference (assignment of reference)

            Console.WriteLine($"person1: {person1}");
            Console.WriteLine($"person2: {person2}");
            Console.WriteLine($"Are person1 and person2 the same object? {object.ReferenceEquals(person1, person2)}");

            // Modify person2 - this affects the same object that person1 references
            person2.Name = "Jane";
            Console.WriteLine($"After changing person2.Name to Jane:");
            Console.WriteLine($"person1: {person1}"); // Note: person1.Name is now also "Jane"
            Console.WriteLine($"person2: {person2}");
            Console.WriteLine();

            // Demonstrate nullable types
            Console.WriteLine("--- Nullable Types ---");
            GameScore score1 = new GameScore("Player1", 100);
            GameScore score2 = new GameScore("Player2", null); // Score not set yet

            Console.WriteLine($"score1: {score1}");
            Console.WriteLine($"score2: {score2}");

            // Check if nullable value has value
            if (score1.Score.HasValue)
            {
                Console.WriteLine($"score1's score is: {score1.Score.Value}");
            }

            if (!score2.Score.HasValue)
            {
                Console.WriteLine($"score2's score is not set yet");
            }

            // Use null-coalescing operator
            int finalScore = score2.Score ?? 0; // Will be 0 since Score is null
            Console.WriteLine($"Default score for player2 if not set: {finalScore}");
            Console.WriteLine();

            // Demonstrate tuples
            Console.WriteLine("--- Tuples ---");
            // Creating tuples
            var personTuple = (Name: "Alice", Age: 25, City: "New York");
            var coordinates = (X: 10.5, Y: 20.3);
            
            Console.WriteLine($"Person tuple: {personTuple}");
            Console.WriteLine($"Coordinates tuple: {coordinates}");
            Console.WriteLine($"Person name: {personTuple.Name}, Age: {personTuple.Age}");

            // Deconstructing tuples
            var (name, age, city) = personTuple;
            Console.WriteLine($"Deconstructed - Name: {name}, Age: {age}, City: {city}");

            // Returning tuples from methods
            var stats = CalculateStats(5, 10, 15);
            Console.WriteLine($"Statistics - Sum: {stats.sum}, Average: {stats.average:F2}, Max: {stats.max}");

            Console.WriteLine("\nStruct and related concepts demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        // Method that returns a tuple
        static (int sum, double average, int max) CalculateStats(int a, int b, int c)
        {
            int sum = a + b + c;
            double average = sum / 3.0;
            int max = Math.Max(Math.Max(a, b), c);
            return (sum, average, max);
        }
    }
}