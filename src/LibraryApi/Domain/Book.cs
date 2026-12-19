namespace LibraryApi.Domain;

/// <summary>
/// Entidade Book do catálogo da Biblioteca CPE (RFC-001).
/// Protege suas próprias invariantes (título, autor, ISBN e contagem de exemplares).
/// </summary>
public sealed class Book
{
    public const int MaxTitleLength = 150;
    public const int MaxAuthorLength = 100;

    public Guid Id { get; }
    public string Title { get; }
    public string Author { get; }
    public Isbn Isbn { get; }
    public int TotalCopies { get; }
    public int AvailableCopies { get; }
    public DateTime CreatedAtUtc { get; }

    public int BorrowedCopies => TotalCopies - AvailableCopies;

    private Book(
        Guid id,
        string title,
        string author,
        Isbn isbn,
        int totalCopies,
        int availableCopies,
        DateTime createdAtUtc)
    {
        Id = id;
        Title = title;
        Author = author;
        Isbn = isbn;
        TotalCopies = totalCopies;
        AvailableCopies = availableCopies;
        CreatedAtUtc = createdAtUtc;
    }

    public static Book Create(
        string? title,
        string? author,
        string? rawIsbn,
        int totalCopies,
        DateTime? createdAtUtc = null)
    {
        var validatedTitle = ValidateTitle(title);
        var validatedAuthor = ValidateAuthor(author);
        var validatedIsbn = Isbn.Create(rawIsbn);
        ValidateTotalCopies(totalCopies);

        return new Book(
            id: Guid.NewGuid(),
            title: validatedTitle,
            author: validatedAuthor,
            isbn: validatedIsbn,
            totalCopies: totalCopies,
            availableCopies: totalCopies,
            createdAtUtc: createdAtUtc ?? DateTime.UtcNow);
    }

    /// <summary>
    /// Retorna uma nova instância atualizada (D-02), preservando Id, CreatedAtUtc e a
    /// quantidade de exemplares emprestados (RN-04).
    /// </summary>
    public Book WithUpdatedDetails(string? title, string? author, string? rawIsbn, int newTotalCopies)
    {
        var validatedTitle = ValidateTitle(title);
        var validatedAuthor = ValidateAuthor(author);
        var validatedIsbn = Isbn.Create(rawIsbn);
        ValidateTotalCopies(newTotalCopies);

        if (newTotalCopies < BorrowedCopies)
        {
            throw new DomainConflictException(
                $"Não é possível reduzir o total para {newTotalCopies} pois existem {BorrowedCopies} exemplar(es) emprestado(s).");
        }

        var newAvailableCopies = newTotalCopies - BorrowedCopies;

        return new Book(
            id: Id,
            title: validatedTitle,
            author: validatedAuthor,
            isbn: validatedIsbn,
            totalCopies: newTotalCopies,
            availableCopies: newAvailableCopies,
            createdAtUtc: CreatedAtUtc);
    }

    /// <summary>
    /// Retorna uma cópia com AvailableCopies reduzido em 1 (usado em cenários de empréstimo / testes de RN-04).
    /// </summary>
    public Book WithBorrowedCopy()
    {
        if (AvailableCopies <= 0)
            throw new DomainConflictException("Não há exemplares disponíveis para empréstimo.");

        return new Book(
            id: Id,
            title: Title,
            author: Author,
            isbn: Isbn,
            totalCopies: TotalCopies,
            availableCopies: AvailableCopies - 1,
            createdAtUtc: CreatedAtUtc);
    }

    /// <summary>
    /// Retorna uma cópia com AvailableCopies incrementado em 1 (usado em cenários de devolução).
    /// </summary>
    public Book WithReturnedCopy()
    {
        if (AvailableCopies >= TotalCopies)
            throw new DomainConflictException("Todos os exemplares deste livro já estão disponíveis.");

        return new Book(
            id: Id,
            title: Title,
            author: Author,
            isbn: Isbn,
            totalCopies: TotalCopies,
            availableCopies: AvailableCopies + 1,
            createdAtUtc: CreatedAtUtc);
    }

    private static string ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainValidationException("O título do livro é obrigatório.");

        var trimmed = title.Trim();
        if (trimmed.Length > MaxTitleLength)
            throw new DomainValidationException($"O título deve ter no máximo {MaxTitleLength} caracteres.");

        return trimmed;
    }

    private static string ValidateAuthor(string? author)
    {
        if (string.IsNullOrWhiteSpace(author))
            throw new DomainValidationException("O autor do livro é obrigatório.");

        var trimmed = author.Trim();
        if (trimmed.Length > MaxAuthorLength)
            throw new DomainValidationException($"O autor deve ter no máximo {MaxAuthorLength} caracteres.");

        return trimmed;
    }

    private static void ValidateTotalCopies(int totalCopies)
    {
        if (totalCopies < 1)
            throw new DomainValidationException("A quantidade total de exemplares deve ser de pelo menos 1.");
    }
}
