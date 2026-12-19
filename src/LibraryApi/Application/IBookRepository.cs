using LibraryApi.Domain;

namespace LibraryApi.Application;

/// <summary>
/// Contrato de persistência de livros. Permite trocar InMemory por SQL/EF Core sem alterar
/// o Domínio nem a camada de Aplicação.
/// </summary>
public interface IBookRepository
{
    IReadOnlyList<Book> GetAll();
    Book? GetById(Guid id);
    bool TryAdd(Book book);
    bool TryUpdate(Book book);
    bool Delete(Guid id);
}
