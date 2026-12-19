using LibraryApi.Application;
using LibraryApi.Domain;

namespace LibraryApi.Infrastructure;

/// <summary>
/// Carrega 5 livros de exemplo ao subir a API localmente (não roda no ambiente de testes).
/// </summary>
public static class BookSeed
{
    public static void Seed(IBookRepository repository)
    {
        var now = DateTime.UtcNow;

        var sampleBooks = new[]
        {
            Book.Create("Clean Code", "Robert C. Martin", "978-0-13-235088-4", 3, now.AddDays(-5)),
            Book.Create("Domain-Driven Design", "Eric Evans", "978-0-32-112521-7", 2, now.AddDays(-4)),
            Book.Create("Refactoring", "Martin Fowler", "978-0-13-475759-9", 2, now.AddDays(-3)),
            Book.Create("The Pragmatic Programmer", "David Thomas e Andrew Hunt", "978-0-13-595705-9", 4, now.AddDays(-2)),
            Book.Create("Designing Data-Intensive Applications", "Martin Kleppmann", "978-1-44-937332-0", 1, now.AddDays(-1)),
        };

        foreach (var book in sampleBooks)
        {
            repository.TryAdd(book);
        }
    }
}
