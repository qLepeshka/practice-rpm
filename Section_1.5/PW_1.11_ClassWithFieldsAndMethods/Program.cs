using System;

namespace PW_1._11_ClassWithFieldsAndMethods
{
    // Define a simple class with fields and methods
    public class Student
    {
        // Fields (properties)
        private string name;
        private int age;
        private string studentId;
        private double gpa;

        // Constructor
        public Student(string name, int age, string studentId, double gpa)
        {
            this.name = name;
            this.age = age;
            this.studentId = studentId;
            this.gpa = gpa;
        }

        // Default constructor
        public Student()
        {
            name = "";
            age = 0;
            studentId = "";
            gpa = 0.0;
        }

        // Properties to access private fields
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public string StudentId
        {
            get { return studentId; }
            set { studentId = value; }
        }

        public double Gpa
        {
            get { return gpa; }
            set { gpa = value; }
        }

        // Methods
        public void DisplayInfo()
        {
            Console.WriteLine($"Student Information:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Student ID: {studentId}");
            Console.WriteLine($"GPA: {gpa}");
            Console.WriteLine();
        }

        public bool IsHonorStudent()
        {
            return gpa >= 3.5;
        }

        public void Study(int hours)
        {
            Console.WriteLine($"{name} studied for {hours} hours.");
            if (hours > 10)
            {
                Console.WriteLine("Great dedication to studies!");
            }
        }

        public string GetGradeLevel()
        {
            if (gpa >= 4.0)
                return "A";
            else if (gpa >= 3.0)
                return "B";
            else if (gpa >= 2.0)
                return "C";
            else if (gpa >= 1.0)
                return "D";
            else
                return "F";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.11: Working with Classes ===");
            Console.WriteLine();

            // Create objects using constructors
            Student student1 = new Student("Alice Johnson", 20, "S001", 3.8);
            Student student2 = new Student("Bob Smith", 19, "S002", 2.5);
            
            // Create object using default constructor and set properties
            Student student3 = new Student();
            student3.Name = "Charlie Brown";
            student3.Age = 21;
            student3.StudentId = "S003";
            student3.Gpa = 3.9;

            // Display information for each student
            student1.DisplayInfo();
            student2.DisplayInfo();
            student3.DisplayInfo();

            // Test other methods
            Console.WriteLine($"{student1.Name} is honor student: {student1.IsHonorStudent()}");
            Console.WriteLine($"{student2.Name} is honor student: {student2.IsHonorStudent()}");
            Console.WriteLine($"{student3.Name} is honor student: {student3.IsHonorStudent()}");
            Console.WriteLine();

            student1.Study(8);
            student3.Study(12);
            Console.WriteLine();

            Console.WriteLine($"{student1.Name}'s grade level: {student1.GetGradeLevel()}");
            Console.WriteLine($"{student2.Name}'s grade level: {student2.GetGradeLevel()}");
            Console.WriteLine($"{student3.Name}'s grade level: {student3.GetGradeLevel()}");

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}