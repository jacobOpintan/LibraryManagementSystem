namespace LibraryManagementSystem.Models;

public class Book
{
    public int Id { get; }
    public string Title { get; }
    public string Author { get; }
    public int AvailableCopies { get; private set; }

    public Book(int id, string title, string author, int availableCopies)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Book title cannot be empty.");

        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author cannot be empty.");

        if (availableCopies < 0)
            throw new ArgumentException("Available copies cannot be negative.");

        Id = id;
        Title = title;
        Author = author;
        AvailableCopies = availableCopies;
    }

    public void BorrowCopy()
    {
        if (AvailableCopies <= 0)
            throw new InvalidOperationException("No available copies.");

        AvailableCopies--;
    }

    public void ReturnCopy()
    {
        AvailableCopies++;
    }
}