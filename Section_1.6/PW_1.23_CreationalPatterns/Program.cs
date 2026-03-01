using System;
using System.Collections.Generic;

namespace PW_1._23_CreationalPatterns
{
    // Product interface
    public interface IPrinter
    {
        void Print(string document);
        void Scan(string document);
    }

    // Concrete products
    public class LaserPrinter : IPrinter
    {
        public void Print(string document)
        {
            Console.WriteLine($"Laser printing: {document}");
        }

        public void Scan(string document)
        {
            Console.WriteLine($"Laser scanning: {document}");
        }
    }

    public class InkjetPrinter : IPrinter
    {
        public void Print(string document)
        {
            Console.WriteLine($"Inkjet printing: {document}");
        }

        public void Scan(string document)
        {
            Console.WriteLine($"Inkjet scanning: {document}");
        }
    }

    public class DotMatrixPrinter : IPrinter
    {
        public void Print(string document)
        {
            Console.WriteLine($"Dot matrix printing: {document}");
        }

        public void Scan(string document)
        {
            Console.WriteLine($"Dot matrix scanning: {document} (simulated)");
        }
    }

    // Factory Method pattern
    public abstract class PrinterFactory
    {
        public abstract IPrinter CreatePrinter();

        // Business logic that uses the factory method
        public void ProcessDocument(string document)
        {
            IPrinter printer = CreatePrinter();
            printer.Print(document);
        }
    }

    public class LaserPrinterFactory : PrinterFactory
    {
        public override IPrinter CreatePrinter()
        {
            Console.WriteLine("Creating Laser Printer");
            return new LaserPrinter();
        }
    }

    public class InkjetPrinterFactory : PrinterFactory
    {
        public override IPrinter CreatePrinter()
        {
            Console.WriteLine("Creating Inkjet Printer");
            return new InkjetPrinter();
        }
    }

    public class DotMatrixPrinterFactory : PrinterFactory
    {
        public override IPrinter CreatePrinter()
        {
            Console.WriteLine("Creating Dot Matrix Printer");
            return new DotMatrixPrinter();
        }
    }

    // Abstract Factory pattern
    public interface IDeviceFactory
    {
        IPrinter CreatePrinter();
        IScanner CreateScanner();
    }

    public interface IScanner
    {
        void Scan(string document);
    }

    public class LaserScanner : IScanner
    {
        public void Scan(string document)
        {
            Console.WriteLine($"Laser scanning: {document}");
        }
    }

    public class InkjetScanner : IScanner
    {
        public void Scan(string document)
        {
            Console.WriteLine($"Inkjet scanning: {document}");
        }
    }

    public class LaserDeviceFactory : IDeviceFactory
    {
        public IPrinter CreatePrinter()
        {
            return new LaserPrinter();
        }

        public IScanner CreateScanner()
        {
            return new LaserScanner();
        }
    }

    public class InkjetDeviceFactory : IDeviceFactory
    {
        public IPrinter CreatePrinter()
        {
            return new InkjetPrinter();
        }

        public IScanner CreateScanner()
        {
            return new InkjetScanner();
        }
    }

    // Singleton pattern
    public sealed class PrintManager
    {
        private static volatile PrintManager instance;
        private static readonly object lockObject = new object();
        private List<string> printJobs = new List<string>();

        private PrintManager() { }

        public static PrintManager Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new PrintManager();
                        }
                    }
                }
                return instance;
            }
        }

        public void AddPrintJob(string document)
        {
            printJobs.Add(document);
            Console.WriteLine($"Added print job: {document}");
        }

        public void ProcessPrintJobs()
        {
            Console.WriteLine($"Processing {printJobs.Count} print jobs:");
            foreach (string job in printJobs)
            {
                Console.WriteLine($"  Printing: {job}");
            }
            printJobs.Clear();
        }

        public int JobCount => printJobs.Count;
    }

    // Builder pattern
    public class Report
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Footer { get; set; }
        public List<string> Sections { get; set; } = new List<string>();

        public override string ToString()
        {
            return $"Report: {Title}\nSections: {Sections.Count}\nContent preview: {Content?.Substring(0, Math.Min(50, Content.Length ?? 0))}...\nFooter: {Footer}";
        }
    }

    public interface IReportBuilder
    {
        IReportBuilder SetTitle(string title);
        IReportBuilder AddSection(string section);
        IReportBuilder SetContent(string content);
        IReportBuilder SetFooter(string footer);
        Report Build();
    }

    public class ReportBuilder : IReportBuilder
    {
        private Report report = new Report();

        public IReportBuilder SetTitle(string title)
        {
            report.Title = title;
            return this;
        }

        public IReportBuilder AddSection(string section)
        {
            report.Sections.Add(section);
            return this;
        }

        public IReportBuilder SetContent(string content)
        {
            report.Content = content;
            return this;
        }

        public IReportBuilder SetFooter(string footer)
        {
            report.Footer = footer;
            return this;
        }

        public Report Build()
        {
            return report;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.23: Using Creational Patterns ===");
            Console.WriteLine();

            // Factory Method pattern
            Console.WriteLine("--- Factory Method Pattern ---");
            PrinterFactory[] factories = {
                new LaserPrinterFactory(),
                new InkjetPrinterFactory(),
                new DotMatrixPrinterFactory()
            };

            foreach (var factory in factories)
            {
                factory.ProcessDocument($"Sample document for {factory.GetType().Name}");
                Console.WriteLine();
            }

            // Abstract Factory pattern
            Console.WriteLine("--- Abstract Factory Pattern ---");
            IDeviceFactory laserFactory = new LaserDeviceFactory();
            IDeviceFactory inkjetFactory = new InkjetDeviceFactory();

            IPrinter laserPrinter = laserFactory.CreatePrinter();
            IScanner laserScanner = laserFactory.CreateScanner();
            IPrinter inkjetPrinter = inkjetFactory.CreatePrinter();
            IScanner inkjetScanner = inkjetFactory.CreateScanner();

            laserPrinter.Print("Laser doc");
            laserScanner.Scan("Laser scan");
            inkjetPrinter.Print("Inkjet doc");
            inkjetScanner.Scan("Inkjet scan");
            Console.WriteLine();

            // Singleton pattern
            Console.WriteLine("--- Singleton Pattern ---");
            PrintManager manager1 = PrintManager.Instance;
            PrintManager manager2 = PrintManager.Instance;

            Console.WriteLine($"Same instance? {manager1 == manager2}");

            manager1.AddPrintJob("Document 1");
            manager2.AddPrintJob("Document 2");
            manager1.AddPrintJob("Document 3");

            Console.WriteLine($"Number of jobs: {manager1.JobCount}");
            manager1.ProcessPrintJobs();
            Console.WriteLine();

            // Builder pattern
            Console.WriteLine("--- Builder Pattern ---");
            IReportBuilder builder = new ReportBuilder();

            Report complexReport = builder
                .SetTitle("Annual Financial Report")
                .SetContent("This report contains comprehensive financial data...")
                .AddSection("Executive Summary")
                .AddSection("Revenue Analysis")
                .AddSection("Expense Breakdown")
                .AddSection("Profit Margins")
                .SetFooter("Confidential - Internal Use Only")
                .Build();

            Console.WriteLine(complexReport);
            Console.WriteLine();

            Report simpleReport = new ReportBuilder()
                .SetTitle("Daily Summary")
                .SetContent("Today's key metrics...")
                .SetFooter("Generated automatically")
                .Build();

            Console.WriteLine("Simple report:");
            Console.WriteLine(simpleReport);

            Console.WriteLine("\nCreational patterns demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}