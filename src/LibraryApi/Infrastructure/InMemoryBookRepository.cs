using LibraryApi.Application;
using LibraryApi.Domain;

namespace LibraryApi.Infrastructure;

/// <summary>
/// Repositório em memória thread-safe (RNF-02, D-03).
/// Garante unicidade de ISBN de forma atômica via lock.
/// </summary>
public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly object _lock = new();
    private readonly Dictionary<Guid, Book> _books = [];

    public IReadOnlyList<Book> GetAll()
    {
        lock (_lock)
        {
            return _books.Values.ToList();
        }
    }

    public Book? GetById(Guid id)
    {
        lock (_lock)
        {
            return _books.GetValueOrDefault(id);
        }
    }

    public bool TryAdd(Book book)
    {
        lock (_lock)
        {
            if (_books.Values.Any(existing => existing.Isbn == book.Isbn))
                return false;

            _books[book.Id] = book;
            return true;
        }
    }

    public bool TryUpdate(Book book)
    {
        lock (_lock)
        {
            if (!_books.ContainsKey(book.Id))
                return false;

            if (_books.Values.Any(existing => existing.Id != book.Id && existing.Isbn == book.Isbn))
                return false;

            _books[book.Id] = book;
            return true;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_lock)
        {
            return _books.Remove(id);
        }
    }
}
