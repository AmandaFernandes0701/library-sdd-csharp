using LibraryApi.Domain;

namespace LibraryApi.Application;

/// <summary>
/// Serviço de aplicação responsável por orquestrar os casos de uso do catálogo (RFC-001).
/// </summary>
public sealed class BookService(IBookRepository repository)
{
    public IReadOnlyList<BookResponse> GetAll()
    {
        return repository
            .GetAll()
            .OrderByDescending(book => book.CreatedAtUtc)
            .Select(BookResponse.FromEntity)
            .ToList();
    }

    public BookResponse GetById(Guid id)
    {
        var book = repository.GetById(id)
            ?? throw new DomainNotFoundException("Livro não encontrado.");

        return BookResponse.FromEntity(book);
    }

    public BookResponse Create(CreateBookRequest request)
    {
        var book = Book.Create(request.Title, request.Author, request.Isbn, request.TotalCopies);

        if (!repository.TryAdd(book))
            throw new DomainConflictException("Já existe um livro cadastrado com este ISBN.");

        return BookResponse.FromEntity(book);
    }

    public BookResponse Update(Guid id, UpdateBookRequest request)
    {
        var existing = repository.GetById(id)
            ?? throw new DomainNotFoundException("Livro não encontrado.");

        var updated = existing.WithUpdatedDetails(
            request.Title,
            request.Author,
            request.Isbn,
            request.TotalCopies);

        if (!repository.TryUpdate(updated))
            throw new DomainConflictException("Já existe outro livro cadastrado com este ISBN.");

        return BookResponse.FromEntity(updated);
    }

    public void Delete(Guid id)
    {
        if (!repository.Delete(id))
            throw new DomainNotFoundException("Livro não encontrado.");
    }
}
