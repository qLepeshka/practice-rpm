using System;
using System.Collections.Generic;

namespace PW_1._24_StructuralPatterns
{
    // Component class for Composite pattern
    public abstract class SchoolComponent
    {
        protected string name;
        
        public SchoolComponent(string name)
        {
            this.name = name;
        }
        
        public abstract void DisplayInfo();
        public abstract double CalculateTotalBudget();
    }

    // Leaf class for the composite pattern
    public class Classroom : SchoolComponent
    {
        public int Capacity { get; set; }
        public string Subject { get; set; }
        public double Budget { get; set; }
        
        public Classroom(string name, int capacity, string subject, double budget) : base(name)
        {
            Capacity = capacity;
            Subject = subject;
            Budget = budget;
        }
        
        public override void DisplayInfo()
        {
            Console.WriteLine($"  Classroom: {name}, Subject: {Subject}, Capacity: {Capacity}, Budget: ${Budget:F2}");
        }
        
        public override double CalculateTotalBudget()
        {
            return Budget;
        }
    }

    // Composite class for the composite pattern
    public class Department : SchoolComponent
    {
        private List<SchoolComponent> components = new List<SchoolComponent>();
        
        public Department(string name) : base(name)
        {
        }
        
        public void Add(SchoolComponent component)
        {
            components.Add(component);
        }
        
        public void Remove(SchoolComponent component)
        {
            components.Remove(component);
        }
        
        public override void DisplayInfo()
        {
            Console.WriteLine($"Department: {name}");
            foreach (var component in components)
            {
                component.DisplayInfo();
            }
        }
        
        public override double CalculateTotalBudget()
        {
            double total = 0;
            foreach (var component in components)
            {
                total += component.CalculateTotalBudget();
            }
            return total;
        }
    }

    // Adapter pattern
    public interface IAdvancedMediaPlayer
    {
        void PlayVlc(string fileName);
        void PlayMp4(string fileName);
    }

    public class VlcPlayer : IAdvancedMediaPlayer
    {
        public void PlayVlc(string fileName)
        {
            Console.WriteLine($"Playing VLC file: {fileName}");
        }
        
        public void PlayMp4(string fileName)
        {
            // Do nothing - VlcPlayer doesn't support MP4
        }
    }

    public class Mp4Player : IAdvancedMediaPlayer
    {
        public void PlayVlc(string fileName)
        {
            // Do nothing - Mp4Player doesn't support VLC
        }
        
        public void PlayMp4(string fileName)
        {
            Console.WriteLine($"Playing MP4 file: {fileName}");
        }
    }

    public interface IMediaPlayer
    {
        void Play(string audioType, string fileName);
    }

    public class MediaAdapter : IMediaPlayer
    {
        private IAdvancedMediaPlayer advancedMusicPlayer;

        public MediaAdapter(string audioType)
        {
            if (audioType.ToUpper().Equals("VLC"))
            {
                advancedMusicPlayer = new VlcPlayer();
            }
            else if (audioType.ToUpper().Equals("MP4"))
            {
                advancedMusicPlayer = new Mp4Player();
            }
        }

        public void Play(string audioType, string fileName)
        {
            if (audioType.ToUpper().Equals("VLC"))
            {
                advancedMusicPlayer.PlayVlc(fileName);
            }
            else if (audioType.ToUpper().Equals("MP4"))
            {
                advancedMusicPlayer.PlayMp4(fileName);
            }
        }
    }

    public class AudioPlayer : IMediaPlayer
    {
        private MediaAdapter mediaAdapter;

        public void Play(string audioType, string fileName)
        {
            if (audioType.ToUpper().Equals("MP3"))
            {
                Console.WriteLine($"Playing MP3 file: {fileName}");
            }
            else if (audioType.ToUpper().Equals("VLC") || audioType.ToUpper().Equals("MP4"))
            {
                mediaAdapter = new MediaAdapter(audioType);
                mediaAdapter.Play(audioType, fileName);
            }
            else
            {
                Console.WriteLine($"Invalid media type: {audioType}");
            }
        }
    }

    // Facade pattern
    public class Computer
    {
        public void TurnOnPower()
        {
            Console.WriteLine("Power ON");
        }
        
        public void LoadOS()
        {
            Console.WriteLine("Loading OS");
        }
        
        public void WelcomeUser()
        {
            Console.WriteLine("Welcome User");
        }
    }

    public class ComputerFacade
    {
        private Computer computer;
        
        public ComputerFacade()
        {
            computer = new Computer();
        }
        
        public void TurnOn()
        {
            computer.TurnOnPower();
            computer.LoadOS();
            computer.WelcomeUser();
        }
    }

    // Proxy pattern
    public interface IBankAccount
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);
        decimal GetBalance();
    }

    public class BankAccount : IBankAccount
    {
        private decimal balance;
        
        public BankAccount(decimal initialBalance)
        {
            balance = initialBalance;
        }
        
        public void Deposit(decimal amount)
        {
            balance += amount;
            Console.WriteLine($"Deposited: ${amount:F2}, New Balance: ${balance:F2}");
        }
        
        public void Withdraw(decimal amount)
        {
            if (balance >= amount)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew: ${amount:F2}, New Balance: ${balance:F2}");
            }
            else
            {
                Console.WriteLine($"Insufficient funds for withdrawal of ${amount:F2}. Balance: ${balance:F2}");
            }
        }
        
        public decimal GetBalance()
        {
            return balance;
        }
    }

    public class BankAccountProxy : IBankAccount
    {
        private BankAccount realAccount;
        private string password;
        
        public BankAccountProxy(decimal initialBalance, string password)
        {
            realAccount = new BankAccount(initialBalance);
            this.password = password;
        }
        
        private bool Authenticate()
        {
            Console.Write("Enter password: ");
            string input = Console.ReadLine();
            return input == password;
        }
        
        public void Deposit(decimal amount)
        {
            if (Authenticate())
            {
                realAccount.Deposit(amount);
            }
            else
            {
                Console.WriteLine("Authentication failed. Deposit denied.");
            }
        }
        
        public void Withdraw(decimal amount)
        {
            if (Authenticate())
            {
                realAccount.Withdraw(amount);
            }
            else
            {
                Console.WriteLine("Authentication failed. Withdrawal denied.");
            }
        }
        
        public decimal GetBalance()
        {
            if (Authenticate())
            {
                return realAccount.GetBalance();
            }
            else
            {
                Console.WriteLine("Authentication failed. Balance inquiry denied.");
                return -1;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.24: Using Structural Patterns ===");
            Console.WriteLine();

            // Composite pattern
            Console.WriteLine("--- Composite Pattern ---");
            Department mathDept = new Department("Mathematics Department");
            mathDept.Add(new Classroom("Algebra 101", 30, "Algebra", 5000));
            mathDept.Add(new Classroom("Calculus 201", 25, "Calculus", 6000));

            Department scienceDept = new Department("Science Department");
            scienceDept.Add(new Classroom("Physics Lab", 20, "Physics", 8000));
            scienceDept.Add(new Classroom("Chemistry Lab", 18, "Chemistry", 7500));

            Department school = new Department("High School");
            school.Add(mathDept);
            school.Add(scienceDept);

            school.DisplayInfo();
            Console.WriteLine($"Total School Budget: ${school.CalculateTotalBudget():F2}");
            Console.WriteLine();

            // Adapter pattern
            Console.WriteLine("--- Adapter Pattern ---");
            IMediaPlayer audioPlayer = new AudioPlayer();
            
            audioPlayer.Play("mp3", "song1.mp3");
            audioPlayer.Play("vlc", "movie.vlc");
            audioPlayer.Play("mp4", "video.mp4");
            audioPlayer.Play("avi", "clip.avi");
            Console.WriteLine();

            // Facade pattern
            Console.WriteLine("--- Facade Pattern ---");
            ComputerFacade computer = new ComputerFacade();
            computer.TurnOn();
            Console.WriteLine();

            // Proxy pattern
            Console.WriteLine("--- Proxy Pattern ---");
            IBankAccount account = new BankAccountProxy(1000, "secret123");
            
            Console.WriteLine("Attempting to deposit $200:");
            account.Deposit(200);
            
            Console.WriteLine("\nAttempting to withdraw $150:");
            account.Withdraw(150);
            
            Console.WriteLine("\nAttempting to check balance:");
            Console.WriteLine($"Balance: ${account.GetBalance():F2}");
            
            Console.WriteLine("\nAttempting unauthorized operation:");
            ((BankAccountProxy)account).Withdraw(10000); // This would fail authentication

            Console.WriteLine("\nStructural patterns demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}