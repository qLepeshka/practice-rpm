using System;
using System.Collections.Generic;

namespace PW_1._25_BehavioralPatterns
{
    // Chain of Responsibility pattern
    public abstract class PaymentHandler
    {
        protected PaymentHandler nextHandler;

        public void SetNext(PaymentHandler handler)
        {
            nextHandler = handler;
        }

        public abstract void HandlePayment(decimal amount);
    }

    public class CreditCardHandler : PaymentHandler
    {
        public override void HandlePayment(decimal amount)
        {
            if (amount <= 1000)
            {
                Console.WriteLine($"Paid ${amount:F2} using Credit Card");
            }
            else
            {
                Console.WriteLine($"Credit card limit exceeded for ${amount:F2}. Forwarding to next handler...");
                nextHandler?.HandlePayment(amount);
            }
        }
    }

    public class PayPalHandler : PaymentHandler
    {
        public override void HandlePayment(decimal amount)
        {
            if (amount <= 2000)
            {
                Console.WriteLine($"Paid ${amount:F2} using PayPal");
            }
            else
            {
                Console.WriteLine($"PayPal limit exceeded for ${amount:F2}. Forwarding to next handler...");
                nextHandler?.HandlePayment(amount);
            }
        }
    }

    public class BankTransferHandler : PaymentHandler
    {
        public override void HandlePayment(decimal amount)
        {
            Console.WriteLine($"Paid ${amount:F2} using Bank Transfer (no limit)");
        }
    }

    // Command pattern
    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class Light
    {
        public void TurnOn()
        {
            Console.WriteLine("Light is ON");
        }

        public void TurnOff()
        {
            Console.WriteLine("Light is OFF");
        }
    }

    public class LightOnCommand : ICommand
    {
        private Light light;

        public LightOnCommand(Light light)
        {
            this.light = light;
        }

        public void Execute()
        {
            light.TurnOn();
        }

        public void Undo()
        {
            light.TurnOff();
        }
    }

    public class LightOffCommand : ICommand
    {
        private Light light;

        public LightOffCommand(Light light)
        {
            this.light = light;
        }

        public void Execute()
        {
            light.TurnOff();
        }

        public void Undo()
        {
            light.TurnOn();
        }
    }

    public class RemoteControl
    {
        private ICommand command;
        private Stack<ICommand> commandHistory = new Stack<ICommand>();

        public void SetCommand(ICommand command)
        {
            this.command = command;
        }

        public void PressButton()
        {
            if (command != null)
            {
                command.Execute();
                commandHistory.Push(command);
            }
        }

        public void PressUndo()
        {
            if (commandHistory.Count > 0)
            {
                ICommand lastCommand = commandHistory.Pop();
                lastCommand.Undo();
            }
        }
    }

    // Iterator pattern
    public interface IIterator<T>
    {
        T Current();
        bool HasNext();
        void Next();
    }

    public interface IAggregate<T>
    {
        IIterator<T> CreateIterator();
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public override string ToString()
        {
            return $"{Title} by {Author}";
        }
    }

    public class Library : IAggregate<Book>
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public IIterator<Book> CreateIterator()
        {
            return new LibraryIterator(books);
        }
    }

    public class LibraryIterator : IIterator<Book>
    {
        private List<Book> books;
        private int position = 0;

        public LibraryIterator(List<Book> books)
        {
            this.books = books;
        }

        public Book Current()
        {
            if (position < books.Count)
            {
                return books[position];
            }
            return null;
        }

        public bool HasNext()
        {
            return position < books.Count;
        }

        public void Next()
        {
            if (HasNext())
            {
                position++;
            }
        }
    }

    // Observer pattern
    public interface IObserver
    {
        void Update(string message);
    }

    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify(string message);
    }

    public class NewsAgency : ISubject
    {
        private List<IObserver> observers = new List<IObserver>();
        private string news;

        public void Attach(IObserver observer)
        {
            observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify(string message)
        {
            foreach (var observer in observers)
            {
                observer.Update(message);
            }
        }

        public void SetNews(string news)
        {
            this.news = news;
            Notify(news);
        }
    }

    public class NewsChannel : IObserver
    {
        private string name;

        public NewsChannel(string name)
        {
            this.name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine($"{name} received news: {message}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.25: Using Behavioral Patterns ===");
            Console.WriteLine();

            // Chain of Responsibility pattern
            Console.WriteLine("--- Chain of Responsibility Pattern ---");
            PaymentHandler creditCard = new CreditCardHandler();
            PaymentHandler paypal = new PayPalHandler();
            PaymentHandler bankTransfer = new BankTransferHandler();

            creditCard.SetNext(paypal);
            paypal.SetNext(bankTransfer);

            List<decimal> paymentAmounts = new List<decimal> { 500, 1500, 3000, 800 };
            
            foreach (decimal amount in paymentAmounts)
            {
                Console.WriteLine($"\nProcessing payment of ${amount:F2}:");
                creditCard.HandlePayment(amount);
            }
            Console.WriteLine();

            // Command pattern
            Console.WriteLine("--- Command Pattern ---");
            Light livingRoomLight = new Light();
            RemoteControl remote = new RemoteControl();

            remote.SetCommand(new LightOnCommand(livingRoomLight));
            Console.WriteLine("Turning on the light:");
            remote.PressButton();

            remote.SetCommand(new LightOffCommand(livingRoomLight));
            Console.WriteLine("Turning off the light:");
            remote.PressButton();

            Console.WriteLine("Undoing the last action:");
            remote.PressUndo();
            Console.WriteLine();

            // Iterator pattern
            Console.WriteLine("--- Iterator Pattern ---");
            Library library = new Library();
            library.AddBook(new Book("1984", "George Orwell"));
            library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee"));
            library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald"));

            IIterator<Book> iterator = library.CreateIterator();
            Console.WriteLine("Library books:");
            while (iterator.HasNext())
            {
                Console.WriteLine($"- {iterator.Current()}");
                iterator.Next();
            }
            Console.WriteLine();

            // Observer pattern
            Console.WriteLine("--- Observer Pattern ---");
            NewsAgency agency = new NewsAgency();
            
            NewsChannel channel1 = new NewsChannel("CNN");
            NewsChannel channel2 = new NewsChannel("BBC");
            NewsChannel channel3 = new NewsChannel("Fox News");

            agency.Attach(channel1);
            agency.Attach(channel2);
            agency.Attach(channel3);

            Console.WriteLine("Setting breaking news:");
            agency.SetNews("Stock market reaches all-time high!");

            Console.WriteLine("\nRemoving BBC from observers:");
            agency.Detach(channel2);

            Console.WriteLine("\nSetting another news:");
            agency.SetNews("New programming language released!");

            Console.WriteLine("\nBehavioral patterns demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}