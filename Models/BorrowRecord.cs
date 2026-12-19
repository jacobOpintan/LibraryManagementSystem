namespace LibraryManagementSystem.Models;

public class BorrowRecord
{
    public int Id { get; }
    public int BookId { get; }
    public int BorrowerId { get; }
    public DateTime BorrowDate { get; }
    public bool IsReturned { get; private set; }

    public BorrowRecord(int id, int bookId, int borrowerId)
    {
        if (id <= 0)
        {
            throw new ArgumentException(
                "Record ID must be greater than zero.");
        }

        if (bookId <= 0)
        {
            throw new ArgumentException(
                "Book ID must be greater than zero.");
        }

        if (borrowerId <= 0)
        {
            throw new ArgumentException(
                "Borrower ID must be greater than zero.");
        }

        Id = id;
        BookId = bookId;
        BorrowerId = borrowerId;
        BorrowDate = DateTime.Now;
        IsReturned = false;
    }

    public void MarkAsReturned()
    {
        if (IsReturned)
        {
            throw new InvalidOperationException("This book has already been returned.");
        }

        IsReturned = true;
    }
}