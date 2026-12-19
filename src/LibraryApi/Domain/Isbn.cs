namespace LibraryApi.Domain;

/// <summary>
/// Objeto de Valor (Value Object) imutável para ISBN (RN-02, D-01).
/// Aceita 10 ou 13 dígitos numéricos, normalizando hífens e espaços na criação.
/// </summary>
public sealed record Isbn
{
    public string Value { get; }

    private Isbn(string value)
    {
        Value = value;
    }

    public static Isbn Create(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
            throw new DomainValidationException("O ISBN é obrigatório.");

        var normalized = rawValue
            .Replace("-", string.Empty)
            .Replace(" ", string.Empty)
            .Trim();

        if ((normalized.Length != 10 && normalized.Length != 13) || !normalized.All(char.IsDigit))
            throw new DomainValidationException("O ISBN deve conter exatamente 10 ou 13 dígitos numéricos.");

        return new Isbn(normalized);
    }

    public override string ToString() => Value;
}
