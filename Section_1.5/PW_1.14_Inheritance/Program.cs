using System;

namespace PW_1._14_Inheritance
{
    // Base class
    public abstract class Vehicle
    {
        protected string brand;
        protected string model;
        protected int year;
        protected double price;

        // Constructor
        public Vehicle(string brand, string model, int year, double price)
        {
            this.brand = brand;
            this.model = model;
            this.year = year;
            this.price = price;
        }

        // Virtual method that can be overridden
        public virtual void StartEngine()
        {
            Console.WriteLine($"{brand} {model} engine started.");
        }

        // Virtual method for displaying info
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Vehicle: {year} {brand} {model}, Price: ${price:F2}");
        }

        // Abstract method that must be implemented by derived classes
        public abstract void Honk();
    }

    // Derived class - Car
    public class Car : Vehicle
    {
        private int doors;
        private string fuelType;

        // Constructor
        public Car(string brand, string model, int year, double price, int doors, string fuelType)
            : base(brand, model, year, price)
        {
            this.doors = doors;
            this.fuelType = fuelType;
        }

        // Override the virtual method
        public override void StartEngine()
        {
            Console.WriteLine($"{brand} {model} car engine started with a roar!");
        }

        // Override the display method
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Car, Doors: {doors}, Fuel Type: {fuelType}");
        }

        // Implement the abstract method
        public override void Honk()
        {
            Console.WriteLine($"{brand} {model} goes: Beep beep!");
        }

        // Additional method specific to Car
        public void OpenTrunk()
        {
            Console.WriteLine($"{brand} {model}'s trunk opened.");
        }
    }

    // Derived class - Motorcycle
    public class Motorcycle : Vehicle
    {
        private bool hasSidecar;
        private double engineCC;

        // Constructor
        public Motorcycle(string brand, string model, int year, double price, bool hasSidecar, double engineCC)
            : base(brand, model, year, price)
        {
            this.hasSidecar = hasSidecar;
            this.engineCC = engineCC;
        }

        // Override the virtual method
        public override void StartEngine()
        {
            Console.WriteLine($"{brand} {model} motorcycle engine started with a vroom!");
        }

        // Override the display method
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Motorcycle, Engine: {engineCC}cc, Sidecar: {(hasSidecar ? "Yes" : "No")}");
        }

        // Implement the abstract method
        public override void Honk()
        {
            Console.WriteLine($"{brand} {model} goes: Beep!");
        }

        // Additional method specific to Motorcycle
        public void Wheelie()
        {
            Console.WriteLine($"{brand} {model} performs a wheelie!");
        }
    }

    // Another derived class - Truck
    public class Truck : Vehicle
    {
        private double maxLoadCapacity; // in tons
        private int numberOfAxles;

        // Constructor
        public Truck(string brand, string model, int year, double price, double maxLoadCapacity, int numberOfAxles)
            : base(brand, model, year, price)
        {
            this.maxLoadCapacity = maxLoadCapacity;
            this.numberOfAxles = numberOfAxles;
        }

        // Override the virtual method
        public override void StartEngine()
        {
            Console.WriteLine($"{brand} {model} truck engine started with a rumble!");
        }

        // Override the display method
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Truck, Max Load: {maxLoadCapacity} tons, Axles: {numberOfAxles}");
        }

        // Implement the abstract method
        public override void Honk()
        {
            Console.WriteLine($"{brand} {model} goes: HOOOONK!");
        }

        // Additional method specific to Truck
        public void LoadCargo(double weight)
        {
            if (weight <= maxLoadCapacity)
            {
                Console.WriteLine($"{weight} tons loaded onto {brand} {model} truck.");
            }
            else
            {
                Console.WriteLine($"Cannot load {weight} tons. Exceeds max capacity of {maxLoadCapacity} tons.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.14: Creating Inherited Classes ===");
            Console.WriteLine();

            // Create instances of derived classes
            Car car = new Car("Toyota", "Camry", 2022, 25000.0, 4, "Gasoline");
            Motorcycle moto = new Motorcycle("Harley-Davidson", "Street 750", 2021, 8000.0, false, 750.0);
            Truck truck = new Truck("Volvo", "FH16", 2020, 150000.0, 25.0, 3);

            // Demonstrate inheritance and polymorphism
            Vehicle[] vehicles = { car, moto, truck };

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.DisplayInfo();
                vehicle.StartEngine();
                vehicle.Honk();
                Console.WriteLine();
            }

            // Demonstrate specific methods of derived classes
            Console.WriteLine("Demonstrating specific methods:");
            car.OpenTrunk();
            moto.Wheelie();
            truck.LoadCargo(20.0);
            truck.LoadCargo(30.0); // This should exceed capacity

            Console.WriteLine("\nInheritance demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}