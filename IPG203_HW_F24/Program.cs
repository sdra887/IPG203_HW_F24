using System;
using System.Collections.Generic;

// interface for library items 
public interface ILibraryItem
{
    void DisplayInfo();
    void Use();
}

//abstract base class ///*/
public abstract class LibraryItem : ILibraryItem
{
    private string title;
    private int copies;

    //           Event to alert low stock

    public delegate void AlertHandler(string message);
    public event AlertHandler OnAlert;

    public LibraryItem(string title, int copies)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");

        if (copies < 0)
            throw new ArgumentException("Copies cannot be negative");

        this.title = title;
        this.copies = copies;

        LibraryCatalog.IncrementTotalItems(); // Safely increment total count
    }

    public string Title
    {
        get => title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Title cannot be empty");
            title = value;


        }
    }

    public int Copies
    {
        get => copies;
        private set
        {
            if (value < 0)
                throw new ArgumentException("Copies cannot be negative");
            copies = value;
        }
    }

    public void Borrow()
    {
        if (Copies == 0)
        {
            OnAlert?.Invoke($"No copies available for \"{Title}\"");
            return;
        }

        Copies--;

        if (Copies <= 2)
            OnAlert?.Invoke($"Warning: Only {Copies} copies left for \"{Title}\".");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Title : {Title} | Copies: {Copies}");
    }

    public abstract void Use();
}

//        derived clas
public class Book : LibraryItem
{
    public string Author { get; set; }

    public Book(string title, int copies, string author) : base(title, copies)
    {
        Author = author;
    }

    public override void Use()
    {
        Console.WriteLine($"Reading the book \"{Title}\" by {Author}...");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Author: {Author}");
    }
}

public class Magazine : LibraryItem
{
    public int IssueNumber { get; set; }

    public Magazine(string title, int copies, int issue)
        : base(title, copies)
    {
        IssueNumber = issue;
    }

    public override void Use()
    {
        Console.WriteLine($"Browsing magazine \"{Title}\", Issue {IssueNumber}...");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Issue Number: {IssueNumber}");
    }
}

public class Thesis : LibraryItem
{
    public string Supervisor { get; set; }

    public Thesis(string title, int copies, string supervisor)
        : base(title, copies)
    {
        Supervisor = supervisor;
    }

    public override void Use()
    {
        Console.WriteLine($"Studying thesis \"{Title}\" supervised by {Supervisor}...");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Supervisor: {Supervisor}");
    }
}

// Library Catalog 
public class LibraryCatalog
{
    private List<LibraryItem> items = new List<LibraryItem>();

    public static int TotalItems { get; private set; } = 0;

    // Safe method to increment total items
    public static void IncrementTotalItems()
    {
        TotalItems++;
    }

    public void AddItem(LibraryItem item)
    {
        items.Add(item);
        item.OnAlert += HandleAlert;
    }

    private void HandleAlert(string message)
    {
        Console.WriteLine($"[Alert]: {message}");
    }

    public void ShowAll()
    {
        Console.WriteLine("\n=== Library Contents ===");
        foreach (var item in items)
        {
            item.DisplayInfo();
            Console.WriteLine();
        }
    }

    public void BorrowItem(string title)
    {
        var item = items.Find(i => i.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        if (item == null)
        {
            Console.WriteLine("Item not found.");
            return;
        }
        item.Borrow();
    }
}

// Main Program 
public class Program
{
    public static void Main()
    {

        var catalog = new LibraryCatalog();

        var b1 = new Book("C# Programming", 3, "John Doe");
        var m1 = new Magazine("Tech Today", 5, 12);
        var t1 = new Thesis("AI in Healthcare", 1, "Dr. Smith");

        catalog.AddItem(b1);
        catalog.AddItem(m1);
        catalog.AddItem(t1);

        Console.WriteLine($"Total items: {LibraryCatalog.TotalItems}\n");

        catalog.ShowAll();

        Console.WriteLine("Borrowing items:");
        catalog.BorrowItem("C# Programming");
        catalog.BorrowItem("C# Programming");
        catalog.BorrowItem("C# Programming");
    }
}
