using System;
using System.Collections.Generic;

namespace PW_1._16_StandardInterfaces
{
    // A class that implements multiple standard interfaces
    public class Employee : IComparable<Employee>, IDisposable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        
        private bool disposed = false;

        public Employee(int id, string name, string department, decimal salary, DateTime hireDate)
        {
            Id = id;
            Name = name;
            Department = department;
            Salary = salary;
            HireDate = hireDate;
        }

        // Implementation of IComparable<Employee> interface
        public int CompareTo(Employee other)
        {
            if (other == null) return 1;
            
            // First compare by salary (descending order)
            int salaryComparison = other.Salary.CompareTo(this.Salary);
            if (salaryComparison != 0)
                return salaryComparison;
                
            // If salaries are equal, compare by name
            return this.Name.CompareTo(other.Name);
        }

        // Override ToString method
        public override string ToString()
        {
            return $"Employee[ID={Id}, Name='{Name}', Dept='{Department}', Salary={Salary:C}, HireDate={HireDate:yyyy-MM-dd}]";
        }

        // Implementation of IDisposable interface
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // Free managed resources here
                    Name = null;
                    Department = null;
                }
                
                // Free unmanaged resources here (if any)
                
                disposed = true;
            }
        }

        ~Employee()
        {
            Dispose(false);
        }
    }

    // Another class implementing IComparable for different comparison logic
    public class Product : IComparable<Product>, IEquatable<Product>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedDate { get; set; }

        public Product(int id, string name, decimal price, DateTime createdDate)
        {
            Id = id;
            Name = name;
            Price = price;
            CreatedDate = createdDate;
        }

        // Implementation of IComparable<Product> interface
        public int CompareTo(Product other)
        {
            if (other == null) return 1;
            
            // Compare by price (ascending order)
            return this.Price.CompareTo(other.Price);
        }

        // Implementation of IEquatable<Product> interface
        public bool Equals(Product other)
        {
            if (other == null) return false;
            return this.Id == other.Id && this.Name == other.Name && this.Price == other.Price;
        }

        public override bool Equals(object obj)
        {
            if (obj is Product product)
                return Equals(product);
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Price);
        }

        public override string ToString()
        {
            return $"Product[ID={Id}, Name='{Name}', Price={Price:C}]";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.16: Using Standard Interfaces ===");
            Console.WriteLine();

            // Demonstrate IComparable with Employee
            Console.WriteLine("--- Employee Comparison ---");
            List<Employee> employees = new List<Employee>
            {
                new Employee(3, "John Doe", "IT", 75000, new DateTime(2020, 5, 15)),
                new Employee(1, "Jane Smith", "HR", 65000, new DateTime(2019, 3, 10)),
                new Employee(2, "Bob Johnson", "Finance", 80000, new DateTime(2021, 7, 20)),
                new Employee(4, "Alice Williams", "IT", 75000, new DateTime(2020, 8, 12))
            };

            Console.WriteLine("Employees before sorting:");
            foreach (var emp in employees)
            {
                Console.WriteLine(emp);
            }

            // Sort employees using IComparable implementation (by salary descending, then by name)
            employees.Sort();
            
            Console.WriteLine("\nEmployees after sorting (by salary desc, then by name):");
            foreach (var emp in employees)
            {
                Console.WriteLine(emp);
            }

            // Demonstrate IComparable with Product
            Console.WriteLine("\n--- Product Comparison ---");
            List<Product> products = new List<Product>
            {
                new Product(2, "Laptop", 1200.00m, DateTime.Now.AddDays(-10)),
                new Product(1, "Mouse", 25.00m, DateTime.Now.AddDays(-5)),
                new Product(3, "Keyboard", 75.00m, DateTime.Now.AddDays(-15))
            };

            Console.WriteLine("Products before sorting:");
            foreach (var prod in products)
            {
                Console.WriteLine(prod);
            }

            // Sort products using IComparable implementation (by price ascending)
            products.Sort();
            
            Console.WriteLine("\nProducts after sorting (by price asc):");
            foreach (var prod in products)
            {
                Console.WriteLine(prod);
            }

            // Demonstrate IEquatable
            Console.WriteLine("\n--- IEquatable Demonstration ---");
            Product p1 = new Product(1, "Test Product", 100.00m, DateTime.Now);
            Product p2 = new Product(1, "Test Product", 100.00m, DateTime.Now);
            Product p3 = new Product(2, "Different Product", 100.00m, DateTime.Now);

            Console.WriteLine($"p1.Equals(p2): {p1.Equals(p2)}");  // Should be True
            Console.WriteLine($"p1.Equals(p3): {p1.Equals(p3)}");  // Should be False

            // Demonstrate IDisposable
            Console.WriteLine("\n--- IDisposable Demonstration ---");
            using (Employee tempEmp = new Employee(99, "Temporary Employee", "Temp", 50000, DateTime.Today))
            {
                Console.WriteLine($"Using employee: {tempEmp}");
                // At the end of this block, Dispose() will be called automatically
            }
            Console.WriteLine("Employee disposed automatically after using statement");

            Console.WriteLine("\nStandard interfaces implementation demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}