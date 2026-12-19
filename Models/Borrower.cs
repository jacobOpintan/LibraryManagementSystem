namespace LibraryManagementSystem.Models;

public class Borrower
{
    public int Id { get; }
    public string Name { get; }

    public Borrower(int id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Borrower name cannot be empty.");

        Id = id;
        Name = name;
    }
}