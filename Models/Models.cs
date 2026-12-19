namespace LibraryManagementSystem.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int AvailableCopies { get; set; }

    public Book(int id, string title, string author, int availableCopies)
    {
        Id = id;
        Title = title;
        Author = author;
        AvailableCopies = availableCopies;
    }
}