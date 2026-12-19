namespace LibraryManagementSystem.Models;

public class BorrowRecord
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int BorrowerId { get; set; }
    public DateTime BorrowDate { get; set; }
    public bool IsReturned { get; set; }

    public BorrowRecord(int id, int bookId, int borrowerId, DateTime borrowDate)
    {
        Id = id;
        BookId = bookId;
        BorrowerId = borrowerId;
        BorrowDate = borrowDate;
        IsReturned = false;
    }
}