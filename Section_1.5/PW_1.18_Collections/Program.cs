using System;
using System.Collections.Generic;

namespace PW_1._18_Collections
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.18: Collections ===");
            Console.WriteLine();

            // Demonstrate List<T>
            Console.WriteLine("--- List<T> Collection ---");
            List<string> fruits = new List<string>();
            
            // Adding elements
            fruits.Add("Apple");
            fruits.Add("Banana");
            fruits.Add("Orange");
            fruits.Add("Mango");
            
            Console.WriteLine("Initial list of fruits:");
            foreach (string fruit in fruits)
            {
                Console.WriteLine($"- {fruit}");
            }
            
            // Adding multiple elements at once
            fruits.AddRange(new[] { "Grapes", "Pineapple", "Strawberry" });
            
            Console.WriteLine($"\nAfter adding more fruits, count: {fruits.Count}");
            
            // Inserting at specific position
            fruits.Insert(1, "Kiwi");
            Console.WriteLine($"After inserting Kiwi at index 1: {string.Join(", ", fruits)}");
            
            // Finding elements
            int indexOfBanana = fruits.IndexOf("Banana");
            Console.WriteLine($"Index of Banana: {indexOfBanana}");
            
            bool hasMango = fruits.Contains("Mango");
            Console.WriteLine($"List contains Mango: {hasMango}");
            
            // Removing elements
            fruits.Remove("Orange");
            Console.WriteLine($"After removing Orange: {string.Join(", ", fruits)}");
            
            fruits.RemoveAt(0); // Remove first element
            Console.WriteLine($"After removing first element: {string.Join(", ", fruits)}");
            
            Console.WriteLine();

            // Demonstrate Dictionary<TKey, TValue>
            Console.WriteLine("--- Dictionary<TKey, TValue> Collection ---");
            Dictionary<int, string> studentDictionary = new Dictionary<int, string>();
            
            // Adding key-value pairs
            studentDictionary.Add(101, "Alice Johnson");
            studentDictionary.Add(102, "Bob Smith");
            studentDictionary.Add(103, "Charlie Brown");
            studentDictionary[104] = "Diana Prince"; // Alternative way to add
            
            Console.WriteLine("Initial dictionary:");
            foreach (var kvp in studentDictionary)
            {
                Console.WriteLine($"ID: {kvp.Key}, Name: {kvp.Value}");
            }
            
            // Accessing values by key
            if (studentDictionary.ContainsKey(102))
            {
                Console.WriteLine($"\nStudent with ID 102: {studentDictionary[102]}");
            }
            
            // TryGetValue - safer way to access values
            if (studentDictionary.TryGetValue(105, out string studentName))
            {
                Console.WriteLine($"Student with ID 105: {studentName}");
            }
            else
            {
                Console.WriteLine("Student with ID 105 does not exist");
            }
            
            // Updating values
            studentDictionary[101] = "Alice Williams"; // Update existing value
            Console.WriteLine($"\nUpdated student with ID 101: {studentDictionary[101]}");
            
            // Removing elements
            bool removed = studentDictionary.Remove(103);
            Console.WriteLine($"Removed student with ID 103: {removed}");
            
            Console.WriteLine($"Current dictionary count: {studentDictionary.Count}");
            Console.WriteLine();

            // More complex example with custom objects
            Console.WriteLine("--- Complex Collections Example ---");
            List<Student> students = new List<Student>
            {
                new Student(1, "Alice", 20, 3.8),
                new Student(2, "Bob", 19, 3.2),
                new Student(3, "Charlie", 21, 3.9),
                new Student(4, "Diana", 20, 3.5)
            };
            
            Console.WriteLine("Students list:");
            foreach (Student student in students)
            {
                Console.WriteLine(student);
            }
            
            // Find students with GPA > 3.5
            Console.WriteLine("\nStudents with GPA > 3.5:");
            foreach (Student student in students.FindAll(s => s.GPA > 3.5))
            {
                Console.WriteLine(student);
            }
            
            // Find first student with specific condition
            Student topStudent = students.Find(s => s.GPA == students.Max(st => st.GPA));
            Console.WriteLine($"\nTop student: {topStudent}");
            
            // Dictionary with custom objects
            Dictionary<int, Student> studentById = new Dictionary<int, Student>();
            foreach (Student student in students)
            {
                studentById[student.Id] = student;
            }
            
            Console.WriteLine("\nAccessing student by ID from dictionary:");
            if (studentById.TryGetValue(2, out Student foundStudent))
            {
                Console.WriteLine($"Found: {foundStudent}");
            }
            
            Console.WriteLine();

            // Demonstrate Tuples
            Console.WriteLine("--- Tuples (Tuple<T> and ValueTuple) ---");
            
            // Using ValueTuple (C# 7.0+ syntax)
            var person1 = (Name: "John", Age: 30, City: "New York");
            var person2 = ("Jane", 25, "Los Angeles"); // Without field names
            
            Console.WriteLine($"Named tuple: {person1}");
            Console.WriteLine($"Unnamed tuple: {person2}");
            Console.WriteLine($"Person1 name: {person1.Name}, age: {person1.Age}");
            Console.WriteLine($"Person2 item1: {person2.Item1}, item2: {person2.Item2}");
            
            // Tuple in collection
            List<(string Name, int Score)> scores = new List<(string Name, int Score)>
            {
                ("Alice", 95),
                ("Bob", 87),
                ("Charlie", 92)
            };
            
            Console.WriteLine("\nScores list:");
            foreach (var (name, score) in scores)
            {
                Console.WriteLine($"{name}: {score}");
            }
            
            // Return tuple from method
            var stats = CalculateStatistics(new int[] { 85, 90, 78, 92, 88 });
            Console.WriteLine($"\nStatistics - Min: {stats.min}, Max: {stats.max}, Avg: {stats.avg:F2}, Count: {stats.count}");

            Console.WriteLine("\nCollections demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        
        // Method that returns a tuple
        static (int min, int max, double avg, int count) CalculateStatistics(int[] numbers)
        {
            if (numbers.Length == 0)
                return (0, 0, 0, 0);
                
            int min = numbers[0], max = numbers[0];
            int sum = 0;
            
            foreach (int num in numbers)
            {
                if (num < min) min = num;
                if (num > max) max = num;
                sum += num;
            }
            
            return (min, max, (double)sum / numbers.Length, numbers.Length);
        }
    }
    
    // Supporting class for the collections example
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public double GPA { get; set; }

        public Student(int id, string name, int age, double gpa)
        {
            Id = id;
            Name = name;
            Age = age;
            GPA = gpa;
        }

        public override string ToString()
        {
            return $"Student[Id={Id}, Name={Name}, Age={Age}, GPA={GPA}]";
        }
    }
}