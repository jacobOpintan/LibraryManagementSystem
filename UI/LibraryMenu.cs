
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.UI;

public class LibraryMenu
{
    private readonly LibraryService _libraryService;

    public LibraryMenu(LibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n===== LIBRARY MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. View Books");
            Console.WriteLine("3. Register Borrower");
            Console.WriteLine("4. View Borrowers");
            Console.WriteLine("5. Borrow Book");
            Console.WriteLine("6. Return Book");
            Console.WriteLine("7. View Borrowing Records");
            Console.WriteLine("8. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddBook();
                    break;

                case "2":
                    ViewBooks();
                    break;

                case "3":
                    RegisterBorrower();
                    break;

                case "4":
                    ViewBorrowers();
                    break;

                case "5":
                    BorrowBook();
                    break;

                case "6":
                    ReturnBook();
                    break;

                case "7":
                    ViewBorrowingRecords();
                    break;

                case "8":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private void AddBook()
    {
        Console.Write("Enter book title: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("Enter author: ");
        string author = Console.ReadLine() ?? "";

        Console.Write("Enter quantity: ");

        if (!int.TryParse(Console.ReadLine(), out int quantity))
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        try
        {
            _libraryService.AddBook(title, author, quantity);
            Console.WriteLine("Book added successfully.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void ViewBooks()
{
    Console.WriteLine("\n--- BOOK LIST ---");

    var books = _libraryService.GetAllBooks();

    if (books.Count == 0)
    {
        Console.WriteLine("No books available.");
        return;
    }

    foreach (Book book in books)
    {
        Console.WriteLine(
            $"ID: {book.Id} | Title: {book.Title} | Author: {book.Author} | " +
            $"Available: {book.AvailableCopies}/{book.TotalCopies}");
    }
}

    private void RegisterBorrower()
    {
        Console.Write("Enter borrower name: ");
        string name = Console.ReadLine() ?? "";

        try
        {
            _libraryService.RegisterBorrower(name);
            Console.WriteLine("Borrower registered successfully.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void ViewBorrowers()
    {
        Console.WriteLine("\n--- BORROWERS ---");

        foreach (Borrower borrower in _libraryService.GetAllBorrowers())
        {
            Console.WriteLine($"ID: {borrower.Id} | Name: {borrower.Name}");
        }
    }

    private void BorrowBook()
    {
        Console.Write("Enter borrower ID: ");

        if (!int.TryParse(Console.ReadLine(), out int borrowerId))
        {
            Console.WriteLine("Invalid borrower ID.");
            return;
        }

        Console.Write("Enter book ID: ");

        if (!int.TryParse(Console.ReadLine(), out int bookId))
        {
            Console.WriteLine("Invalid book ID.");
            return;
        }

        try
        {
            _libraryService.BorrowBook(borrowerId, bookId);
            Console.WriteLine("Book borrowed successfully.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void ReturnBook()
    {
        Console.Write("Enter borrowing record ID: ");

        if (!int.TryParse(Console.ReadLine(), out int recordId))
        {
            Console.WriteLine("Invalid record ID.");
            return;
        }

        try
        {
            _libraryService.ReturnBook(recordId);
            Console.WriteLine("Book returned successfully.");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private void ViewBorrowingRecords()
    {
        var records = _libraryService.GetBorrowingDetails();

        Console.WriteLine("\nBORROWING RECORDS");

        foreach (var item in records)
        {
            Console.WriteLine(
                $"Record ID: {item.Record.Id} | " +
                $"Book: {item.Book.Title} | " +
                $"Borrower: {item.Borrower.Name} | " +
                $"Date: {item.Record.BorrowDate} | " +
                $"Returned: {(item.Record.IsReturned ? "Yes" : "No")}");
        }
    }
}
