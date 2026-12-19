namespace LibraryManagementSystem.Models;

public class Borrower
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Borrower(int id, string name)
    {
        Id = id;
        Name = name;
    }
}