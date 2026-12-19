
namespace LibraryManagementSystem.Models;

public class Book
{
    public int Id { get; }
    public string Title { get; }
    public string Author { get; }
    public int TotalCopies { get; }
    public int AvailableCopies { get; private set; }

    public Book(int id, string title, string author, int quantity)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Book title cannot be empty.");

        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author cannot be empty.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        Id = id;
        Title = title;
        Author = author;
        TotalCopies = quantity;
        AvailableCopies = quantity;
    }

    public void BorrowCopy()
    {
        if (AvailableCopies <= 0)
            throw new InvalidOperationException("No available copies.");

        AvailableCopies--;
    }

    public void ReturnCopy()
    {
        if (AvailableCopies >= TotalCopies)
            throw new InvalidOperationException(
                "All book copies are already available.");

        AvailableCopies++;
    }
}
