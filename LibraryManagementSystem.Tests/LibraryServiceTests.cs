using Xunit;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Tests;

public class LibraryServiceTests
{
    [Fact]
    public void AddBook_ShouldAddBookSuccessfully()
    {
        var service = new LibraryService();

        service.AddBook("C# in Depth", "Jon Skeet", 5);

        var book = service.GetAllBooks()
            .FirstOrDefault(b => b.Title == "C# in Depth");

        Assert.NotNull(book);
        Assert.Equal(5, book.AvailableCopies);
    }

    [Fact]
    public void AddBook_ShouldRejectEmptyTitle()
    {
        var service = new LibraryService();

        Assert.Throws<ArgumentException>(
            () => service.AddBook("", "Jon Skeet", 5));
    }

    [Fact]
    public void AddBook_ShouldRejectInvalidQuantity()
    {
        var service = new LibraryService();

        Assert.Throws<ArgumentException>(
            () => service.AddBook("C# in Depth", "Jon Skeet", 0));
    }

    [Fact]
    public void RegisterBorrower_ShouldAddBorrowerSuccessfully()
    {
        var service = new LibraryService();

        service.RegisterBorrower("Mary");

        Assert.Contains(
            service.GetAllBorrowers(),
            b => b.Name == "Mary");
    }

    [Fact]
    public void BorrowBook_ShouldReduceAvailableCopies()
    {
        var service = new LibraryService();

        service.BorrowBook(1, 1);

        var book = service.GetAllBooks()
            .First(b => b.Id == 1);

        Assert.Equal(2, book.AvailableCopies);
    }

    [Fact]
    public void BorrowBook_ShouldRejectInvalidBorrower()
    {
        var service = new LibraryService();

        Assert.Throws<InvalidOperationException>(
            () => service.BorrowBook(999, 1));
    }

    [Fact]
    public void BorrowBook_ShouldRejectUnavailableBook()
    {
        var service = new LibraryService();

        Assert.Throws<InvalidOperationException>(
            () => service.BorrowBook(1, 999));
    }

    [Fact]
    public void ReturnBook_ShouldRestoreAvailableCopies()
    {
        var service = new LibraryService();

        service.BorrowBook(1, 1);
        service.ReturnBook(1);

        var book = service.GetAllBooks()
            .First(b => b.Id == 1);

        Assert.Equal(3, book.AvailableCopies);
    }

    [Fact]
    public void ReturnBook_ShouldRejectAlreadyReturnedBook()
    {
        var service = new LibraryService();

        service.BorrowBook(1, 1);
        service.ReturnBook(1);

        Assert.Throws<InvalidOperationException>(
            () => service.ReturnBook(1));
    }

    [Fact]
public void BorrowBook_ShouldRejectWhenAllCopiesAreBorrowed()
{
    var service = new LibraryService();

    service.BorrowBook(1, 1);
    service.BorrowBook(1, 1);
    service.BorrowBook(1, 1);

    Assert.Throws<InvalidOperationException>(
        () => service.BorrowBook(1, 1));
}
[Fact]
public void RegisterBorrower_ShouldRejectEmptyName()
{
    var service = new LibraryService();

    Assert.Throws<ArgumentException>(
        () => service.RegisterBorrower(""));
}
[Fact]
public void ReturnBook_ShouldRejectUnknownRecord()
{
    var service = new LibraryService();

    Assert.Throws<InvalidOperationException>(
        () => service.ReturnBook(999));
}
[Fact]
public void ReturnCopy_ShouldNotExceedTotalCopies()
{
    var book = new LibraryManagementSystem.Models.Book(
        1, "Clean Code", "Robert C. Martin", 3);

    Assert.Throws<InvalidOperationException>(
        () => book.ReturnCopy());
}
[Fact]
public void BorrowRecord_ShouldRejectInvalidRecordId()
{
    Assert.Throws<ArgumentException>(() =>
        new LibraryManagementSystem.Models.BorrowRecord(
            0, 1, 1));
}
[Fact]
public void BorrowRecord_ShouldRejectInvalidBookId()
{
    Assert.Throws<ArgumentException>(() =>
        new LibraryManagementSystem.Models.BorrowRecord(
            1, 0, 1));
}
[Fact]
public void BorrowRecord_ShouldRejectInvalidBorrowerId()
{
    Assert.Throws<ArgumentException>(() =>
        new LibraryManagementSystem.Models.BorrowRecord(
            1, 1, 0));
}
}
