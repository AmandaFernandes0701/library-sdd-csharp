using LibraryApi.Domain;
using Xunit;

namespace LibraryApi.Tests.Unit;

/// <summary>
/// Testes unitários da Entidade Book — mapeados para CT-U04 a CT-U08 de RFC-001/tests.md.
/// </summary>
public sealed class BookTests
{
    [Fact]
    public void CT_U04_Create_ShouldTrimFieldsAndSetAvailableCopiesEqualToTotalCopies()
    {
        var book = Book.Create("  Clean Code  ", "  Robert C. Martin  ", "978-0-13-235088-4", 3);

        Assert.NotEqual(Guid.Empty, book.Id);
        Assert.Equal("Clean Code", book.Title);
        Assert.Equal("Robert C. Martin", book.Author);
        Assert.Equal("9780132350884", book.Isbn.Value);
        Assert.Equal(3, book.TotalCopies);
        Assert.Equal(3, book.AvailableCopies);
    }

    [Theory]
    [InlineData("", "Robert Martin", "9780132350884", 1)]
    [InlineData("   ", "Robert Martin", "9780132350884", 1)]
    [InlineData("Clean Code", "", "9780132350884", 1)]
    [InlineData("Clean Code", "   ", "9780132350884", 1)]
    [InlineData("Clean Code", "Robert Martin", "9780132350884", 0)]
    [InlineData("Clean Code", "Robert Martin", "9780132350884", -2)]
    public void CT_U05_Create_ShouldThrowDomainValidationException_WhenFieldsAreInvalid(
        string title,
        string author,
        string isbn,
        int totalCopies)
    {
        Assert.Throws<DomainValidationException>(() => Book.Create(title, author, isbn, totalCopies));
    }

    [Fact]
    public void CT_U05_Create_ShouldThrowDomainValidationException_WhenTitleExceedsMaxLength()
    {
        var tooLongTitle = new string('A', Book.MaxTitleLength + 1);

        Assert.Throws<DomainValidationException>(() =>
            Book.Create(tooLongTitle, "Robert Martin", "9780132350884", 1));
    }

    [Fact]
    public void CT_U06_WithUpdatedDetails_ShouldRecalculateAvailableCopiesPreservingBorrowedCopies()
    {
        var book = Book.Create("Clean Code", "Robert Martin", "9780132350884", 3)
            .WithBorrowedCopy();

        var updated = book.WithUpdatedDetails("Clean Code (2nd Ed)", "Robert Martin", "9780132350884", 5);

        Assert.Equal(book.Id, updated.Id);
        Assert.Equal(5, updated.TotalCopies);
        Assert.Equal(4, updated.AvailableCopies);
        Assert.Equal(1, updated.BorrowedCopies);
    }

    [Fact]
    public void CT_U07_WithUpdatedDetails_ShouldThrowDomainConflictException_WhenTotalCopiesBelowBorrowed()
    {
        var book = Book.Create("Clean Code", "Robert Martin", "9780132350884", 3)
            .WithBorrowedCopy()
            .WithBorrowedCopy();

        Assert.Throws<DomainConflictException>(() =>
            book.WithUpdatedDetails("Clean Code", "Robert Martin", "9780132350884", 1));
    }

    [Fact]
    public void CT_U08_WithUpdatedDetails_ShouldNotMutateOriginalInstance_WhenUpdateFails()
    {
        var original = Book.Create("Clean Code", "Robert Martin", "9780132350884", 2);

        Assert.Throws<DomainValidationException>(() =>
            original.WithUpdatedDetails("", "Outro Autor", "9780132350884", 5));

        Assert.Equal("Clean Code", original.Title);
        Assert.Equal("Robert Martin", original.Author);
        Assert.Equal(2, original.TotalCopies);
    }
}
