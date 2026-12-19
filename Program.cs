
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<Book> books = new List<Book>();
    static List<Borrower> borrowers = new List<Borrower>();
    static List<BorrowRecord> borrowRecords = new List<BorrowRecord>();

    static int nextBookId = 1;
    static int nextBorrowerId = 1;
    static int nextRecordId = 1;

    static void Main(string[] args)
    {
        books.Add(new Book(nextBookId++, "Clean Code", "Robert C. Martin", 3));
        books.Add(new Book(nextBookId++, "The Pragmatic Programmer", "Andrew Hunt", 2));
        books.Add(new Book(nextBookId++, "Design Patterns", "Gang of Four", 4));

        borrowers.Add(new Borrower(nextBorrowerId++, "John Mensah"));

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

            if (choice == "1")
            {
                Console.Write("Enter book title: ");
                string title = Console.ReadLine() ?? "";

                Console.Write("Enter author: ");
                string author = Console.ReadLine() ?? "";

                Console.Write("Enter quantity: ");
                int quantity;

                if (!int.TryParse(Console.ReadLine(), out quantity))
                {
                    Console.WriteLine("Invalid quantity.");
                }
                else
                {
                    books.Add(new Book(nextBookId++, title, author, quantity));
                    Console.WriteLine("Book added successfully.");
                }
            }
            else if (choice == "2")
            {
                Console.WriteLine("\n--- BOOK LIST ---");

                foreach (Book book in books)
                {
                    Console.WriteLine(
                        $"ID: {book.Id} | Title: {book.Title} | Author: {book.Author} | Available: {book.AvailableCopies}");
                }
            }
            else if (choice == "3")
            {
                Console.Write("Enter borrower name: ");
                string name = Console.ReadLine() ?? "";

                borrowers.Add(new Borrower(nextBorrowerId++, name));

                Console.WriteLine("Borrower registered successfully.");
            }
            else if (choice == "4")
            {
                Console.WriteLine("\n--- BORROWERS ---");

                foreach (Borrower borrower in borrowers)
                {
                    Console.WriteLine($"ID: {borrower.Id} | Name: {borrower.Name}");
                }
            }
            else if (choice == "5")
            {
                Console.Write("Enter borrower ID: ");
                int borrowerId;

                if (!int.TryParse(Console.ReadLine(), out borrowerId))
                {
                    Console.WriteLine("Invalid borrower ID.");
                    continue;
                }

                Borrower? borrower = borrowers.FirstOrDefault(b => b.Id == borrowerId);

                if (borrower == null)
                {
                    Console.WriteLine("Borrower not found.");
                    continue;
                }

                Console.Write("Enter book ID: ");
                int bookId;

                if (!int.TryParse(Console.ReadLine(), out bookId))
                {
                    Console.WriteLine("Invalid book ID.");
                    continue;
                }

                Book? book = books.FirstOrDefault(b => b.Id == bookId);

                if (book == null)
                {
                    Console.WriteLine("Book not found.");
                }
                else if (book.AvailableCopies <= 0)
                {
                    Console.WriteLine("No available copies.");
                }
                else
                {
                    book.AvailableCopies--;

                    borrowRecords.Add(
                        new BorrowRecord(nextRecordId++, bookId, borrowerId, DateTime.Now));

                    Console.WriteLine("Book borrowed successfully.");
                }
            }
            else if (choice == "6")
            {
                Console.Write("Enter borrowing record ID: ");
                int recordId;

                if (!int.TryParse(Console.ReadLine(), out recordId))
                {
                    Console.WriteLine("Invalid record ID.");
                    continue;
                }

                BorrowRecord? record = borrowRecords.FirstOrDefault(
                    r => r.Id == recordId && !r.IsReturned);

                if (record == null)
                {
                    Console.WriteLine("Active borrowing record not found.");
                }
                else
                {
                    Book? book = books.FirstOrDefault(b => b.Id == record.BookId);

                    if (book != null)
                    {
                        book.AvailableCopies++;
                        record.IsReturned = true;

                        Console.WriteLine("Book returned successfully.");
                    }
                }
            }
            else if (choice == "7")
            {
                Console.WriteLine("\n--- BORROWING RECORDS ---");

                foreach (BorrowRecord record in borrowRecords)
                {
                    Book? book = books.FirstOrDefault(b => b.Id == record.BookId);
                    Borrower? borrower = borrowers.FirstOrDefault(b => b.Id == record.BorrowerId);

                    Console.WriteLine(
                        $"Record ID: {record.Id} | Book: {book?.Title} | Borrower: {borrower?.Name} | Date: {record.BorrowDate} | Returned: {record.IsReturned}");
                }
            }
            else if (choice == "8")
            {
                Console.WriteLine("Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }
    }
}

class Book
{
    public int Id;
    public string Title;
    public string Author;
    public int AvailableCopies;

    public Book(int id, string title, string author, int availableCopies)
    {
        Id = id;
        Title = title;
        Author = author;
        AvailableCopies = availableCopies;
    }
}

class Borrower
{
    public int Id;
    public string Name;

    public Borrower(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

class BorrowRecord
{
    public int Id;
    public int BookId;
    public int BorrowerId;
    public DateTime BorrowDate;
    public bool IsReturned;

    public BorrowRecord(int id, int bookId, int borrowerId, DateTime borrowDate)
    {
        Id = id;
        BookId = bookId;
        BorrowerId = borrowerId;
        BorrowDate = borrowDate;
        IsReturned = false;
    }
}
