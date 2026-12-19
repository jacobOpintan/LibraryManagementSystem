
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services;

public class LibraryService
{
    private readonly List<Book> _books = new();
    private readonly List<Borrower> _borrowers = new();
    private readonly List<BorrowRecord> _borrowRecords = new();

    private int _nextBookId = 1;
    private int _nextBorrowerId = 1;
    private int _nextRecordId = 1;

    public LibraryService()
    {
        AddBook("Clean Code", "Robert C. Martin", 3);
        AddBook("The Pragmatic Programmer", "Andrew Hunt", 2);
        AddBook("Design Patterns", "Gang of Four", 4);

        RegisterBorrower("John Mensah");
    }

    public void AddBook(string title, string author, int quantity)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Book title cannot be empty.");

        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author cannot be empty.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        _books.Add(new Book(_nextBookId++, title, author, quantity));
    }

    public void RegisterBorrower(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Borrower name cannot be empty.");

        _borrowers.Add(new Borrower(_nextBorrowerId++, name));
    }

    public IReadOnlyList<Book> GetAllBooks()
    {
        return _books.AsReadOnly();
    }

    public IReadOnlyList<Borrower> GetAllBorrowers()
    {
        return _borrowers.AsReadOnly();
    }

    public IReadOnlyList<BorrowRecord> GetAllBorrowRecords()
    {
        return _borrowRecords.AsReadOnly();
    }

    public void BorrowBook(int borrowerId, int bookId)
    {
        Borrower? borrower = _borrowers.FirstOrDefault(
            b => b.Id == borrowerId);

        if (borrower == null)
            throw new InvalidOperationException("Borrower not found.");

        Book? book = _books.FirstOrDefault(
            b => b.Id == bookId);

        if (book == null)
            throw new InvalidOperationException("Book not found.");

        if (book.AvailableCopies <= 0)
            throw new InvalidOperationException("No available copies.");

        book.BorrowCopy();

        _borrowRecords.Add(
            new BorrowRecord(
                _nextRecordId++,
                bookId,
                borrowerId
                ));
    }

    public void ReturnBook(int recordId)
    {
        BorrowRecord? record = _borrowRecords.FirstOrDefault(
            r => r.Id == recordId && !r.IsReturned);

        if (record == null)
            throw new InvalidOperationException(
                "Active borrowing record not found.");

        Book? book = _books.FirstOrDefault(
            b => b.Id == record.BookId);

        if (book == null)
            throw new InvalidOperationException("Book not found.");

        book.ReturnCopy();
        record.MarkAsReturned();
    }

    public IEnumerable<(BorrowRecord Record, Book Book, Borrower Borrower)>
    GetBorrowingDetails()
    {
        return _borrowRecords.Select(record =>
        {
            Book book = _books.First(b => b.Id == record.BookId);
            Borrower borrower = _borrowers.First(b => b.Id == record.BorrowerId);

            return (record, book, borrower);
        });
    }
}
