using LibraryApi.Domain;

namespace LibraryApi.Application;

public sealed record CreateBookRequest(
    string? Title,
    string? Author,
    string? Isbn,
    int TotalCopies);

public sealed record UpdateBookRequest(
    string? Title,
    string? Author,
    string? Isbn,
    int TotalCopies);

public sealed record BookResponse(
    Guid Id,
    string Title,
    string Author,
    string Isbn,
    int TotalCopies,
    int AvailableCopies,
    DateTime CreatedAtUtc)
{
    public static BookResponse FromEntity(Book book) =>
        new(
            book.Id,
            book.Title,
            book.Author,
            book.Isbn.Value,
            book.TotalCopies,
            book.AvailableCopies,
            book.CreatedAtUtc);
}
