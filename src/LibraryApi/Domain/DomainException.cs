namespace LibraryApi.Domain;

/// <summary>
/// Exceção base para violações de regras de negócio e invariantes do domínio.
/// </summary>
public abstract class DomainException(string message) : Exception(message);

/// <summary>
/// Dados de entrada inválidos (traduzido para HTTP 400 Bad Request).
/// </summary>
public sealed class DomainValidationException(string message) : DomainException(message);

/// <summary>
/// Recurso não encontrado (traduzido para HTTP 404 Not Found).
/// </summary>
public sealed class DomainNotFoundException(string message) : DomainException(message);

/// <summary>
/// Conflito de estado ou unicidade (traduzido para HTTP 409 Conflict).
/// </summary>
public sealed class DomainConflictException(string message) : DomainException(message);
