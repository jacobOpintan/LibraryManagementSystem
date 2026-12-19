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