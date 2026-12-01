using System;
using System.Collections.Generic;

namespace Lab4;

internal class Program
{
    static void Main()
    {
        Library library = new Library();
        library.AddBook(new Book(1, "Kobzar", "Taras Shevchenko"));
        library.AddBook(new Book(2, "The Forest Song", "Lesya Ukrainka"));
        library.AddBook(new Book(3, "The Little Prince", "Antoine de Saint-Exupery"));
        library.AddReader(new Reader(101, "Yaroslav"));
        library.AddReader(new Reader(102, "Olena"));

        library.ShowBooks();
        library.ShowBooks(available: true);

        Console.WriteLine("\nLoans and checks");
        library.LendBook(bookId: 1, readerId: 101);
        library.LendBook(bookId: 1, readerId: 102);
        library.ReturnBook(bookId: 1, readerId: 102);
        library.LendBook(bookId: 99, readerId: 101);
        library.LendBook(bookId: 2, readerId: 999);
        library.ShowReaders();
        library.ShowBooks(available: false);

        Console.WriteLine("\nReturn");
        library.ReturnBook(bookId: 1, readerId: 101);
        library.ShowBooks(available: true);
        library.ShowBooks(available: false);
        library.ShowReaders();
    }
}

internal abstract class LibraryRecord
{
    public int Id { get; }

    protected LibraryRecord(int id)
    {
        Id = id;
    }

    public abstract string GetDescription();
}

internal class Book : LibraryRecord
{
    public string Title { get; }
    public string Author { get; }
    public Reader? Borrower { get; private set; }
    public bool IsAvailable => Borrower is null;

    public Book(int id, string title, string author) : base(id)
    {
        Title = title;
        Author = author;
    }

    public bool TryBorrow(Reader reader)
    {
        if (!IsAvailable)
            return false;

        Borrower = reader;
        return true;
    }

    public bool TryReturn(Reader reader)
    {
        if (Borrower != reader)
            return false;

        Borrower = null;
        return true;
    }

    public override string GetDescription()
    {
        string status = Borrower is null ? "available" : $"borrowed by {Borrower.Name}";
        return $"Book #{Id}: {Title} by {Author} ({status})";
    }
}

internal class Reader : LibraryRecord
{
    public string Name { get; }

    public Reader(int id, string name) : base(id)
    {
        Name = name;
    }

    public override string GetDescription()
    {
        return $"Reader #{Id}: {Name}";
    }
}

internal class Library
{
    private readonly Dictionary<int, Book> books = new();
    private readonly Dictionary<int, Reader> readers = new();

    public void AddBook(Book book)
    {
        if (!books.TryAdd(book.Id, book))
            Console.WriteLine($"A book with ID {book.Id} already exists.");
    }

    public void AddReader(Reader reader)
    {
        if (!readers.TryAdd(reader.Id, reader))
            Console.WriteLine($"A reader with ID {reader.Id} already exists.");
    }

    public void LendBook(int bookId, int readerId)
    {
        if (!books.TryGetValue(bookId, out Book? book))
            Console.WriteLine($"Book #{bookId} was not found.");
        else if (!readers.TryGetValue(readerId, out Reader? reader))
            Console.WriteLine($"Reader #{readerId} was not found.");
        else if (book.TryBorrow(reader))
            Console.WriteLine($"{reader.Name} borrowed {book.Title}.");
        else
            Console.WriteLine($"{book.Title} is already on loan.");
    }

    public void ReturnBook(int bookId, int readerId)
    {
        if (!books.TryGetValue(bookId, out Book? book))
            Console.WriteLine($"Book #{bookId} was not found.");
        else if (!readers.TryGetValue(readerId, out Reader? reader))
            Console.WriteLine($"Reader #{readerId} was not found.");
        else if (book.TryReturn(reader))
            Console.WriteLine($"{reader.Name} returned {book.Title}.");
        else
            Console.WriteLine($"{reader.Name} cannot return {book.Title}: this reader has not borrowed it.");
    }

    public void ShowBooks(bool? available = null)
    {
        string heading = available switch
        {
            true => "Available books",
            false => "Books on loan",
            null => "All books"
        };
        Console.WriteLine($"\n{heading}");
        bool found = false;
        foreach (Book book in books.Values)
        {
            if (available.HasValue && book.IsAvailable != available.Value)
                continue;

            PrintRecord(book);
            found = true;
        }
        if (!found)
            Console.WriteLine("  None.");
    }

    public void ShowReaders()
    {
        Console.WriteLine("\nReaders and their books");
        foreach (Reader reader in readers.Values)
        {
            PrintRecord(reader);
            bool hasBooks = false;
            foreach (Book book in books.Values)
            {
                if (book.Borrower == reader)
                {
                    Console.WriteLine($"    {book.Title}");
                    hasBooks = true;
                }
            }
            if (!hasBooks)
                Console.WriteLine("    No books on loan.");
        }
    }

    private static void PrintRecord(LibraryRecord record)
    {
        Console.WriteLine($"  {record.GetDescription()}");
    }
}
