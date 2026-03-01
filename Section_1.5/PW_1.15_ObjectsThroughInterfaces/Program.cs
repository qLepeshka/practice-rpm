using System;

namespace PW_1._15_ObjectsThroughInterfaces
{
    // Define an interface
    public interface IShape
    {
        double CalculateArea();
        double CalculatePerimeter();
        void DisplayInfo();
    }

    // Implement the interface in different classes
    public class Rectangle : IShape
    {
        private double width;
        private double height;

        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        public double CalculateArea()
        {
            return width * height;
        }

        public double CalculatePerimeter()
        {
            return 2 * (width + height);
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Rectangle: Width={width}, Height={height}");
            Console.WriteLine($"Area: {CalculateArea():F2}, Perimeter: {CalculatePerimeter():F2}");
        }
    }

    public class Circle : IShape
    {
        private double radius;

        public Circle(double radius)
        {
            this.radius = radius;
        }

        public double CalculateArea()
        {
            return Math.PI * radius * radius;
        }

        public double CalculatePerimeter()
        {
            return 2 * Math.PI * radius;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Circle: Radius={radius}");
            Console.WriteLine($"Area: {CalculateArea():F2}, Perimeter: {CalculatePerimeter():F2}");
        }
    }

    public class Triangle : IShape
    {
        private double sideA, sideB, sideC;

        public Triangle(double sideA, double sideB, double sideC)
        {
            // Basic validation to ensure it's a valid triangle
            if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
            {
                throw new ArgumentException("Invalid triangle sides");
            }
            
            this.sideA = sideA;
            this.sideB = sideB;
            this.sideC = sideC;
        }

        public double CalculateArea()
        {
            // Using Heron's formula
            double s = (sideA + sideB + sideC) / 2; // semi-perimeter
            return Math.Sqrt(s * (s - sideA) * (s - sideB) * (s - sideC));
        }

        public double CalculatePerimeter()
        {
            return sideA + sideB + sideC;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Triangle: Sides={sideA}, {sideB}, {sideC}");
            Console.WriteLine($"Area: {CalculateArea():F2}, Perimeter: {CalculatePerimeter():F2}");
        }
    }

    // Another class implementing the same interface
    public class Square : IShape
    {
        private double side;

        public Square(double side)
        {
            this.side = side;
        }

        public double CalculateArea()
        {
            return side * side;
        }

        public double CalculatePerimeter()
        {
            return 4 * side;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Square: Side={side}");
            Console.WriteLine($"Area: {CalculateArea():F2}, Perimeter: {CalculatePerimeter():F2}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.15: Working with Objects Through Interfaces ===");
            Console.WriteLine();

            // Create objects of different classes that implement IShape
            IShape[] shapes = {
                new Rectangle(5.0, 3.0),
                new Circle(4.0),
                new Triangle(3.0, 4.0, 5.0),
                new Square(6.0)
            };

            // Work with all objects through the common interface
            foreach (IShape shape in shapes)
            {
                shape.DisplayInfo();
                Console.WriteLine();
            }

            // Calculate total area of all shapes
            double totalArea = 0;
            foreach (IShape shape in shapes)
            {
                totalArea += shape.CalculateArea();
            }

            Console.WriteLine($"Total area of all shapes: {totalArea:F2}");

            // Find the shape with the largest area
            IShape largestShape = shapes[0];
            foreach (IShape shape in shapes)
            {
                if (shape.CalculateArea() > largestShape.CalculateArea())
                {
                    largestShape = shape;
                }
            }

            Console.WriteLine($"Shape with largest area:");
            largestShape.DisplayInfo();

            Console.WriteLine("\nInterface implementation demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}