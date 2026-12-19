using System.Net;
using System.Net.Http.Json;
using System.Text;
using LibraryApi.Application;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace LibraryApi.Tests.Integration;

/// <summary>
/// Testes de integração e aceitação dos endpoints /api/books.
/// Mapeados 1:1 para CT-I01 a CT-I11 de docs/specs/RFC-001-books-crud/tests.md.
/// Cada teste cria sua própria instância da API (garantia de independência).
/// </summary>
public sealed class BookEndpointsTests : IDisposable
{
    private readonly LibraryApiFactory _factory = new();
    private readonly HttpClient _client;

    public BookEndpointsTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task CT_I01_PostBooks_ShouldCreateBookWithNormalizedIsbnAndLocationHeader()
    {
        var request = new CreateBookRequest("Clean Code", "Robert C. Martin", "978-0-13-235088-4", 3);

        var response = await _client.PostAsJsonAsync("/api/books", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<BookResponse>();
        Assert.NotNull(created);
        Assert.Equal($"/api/books/{created.Id}", response.Headers.Location?.ToString());
        Assert.Equal("Clean Code", created.Title);
        Assert.Equal("9780132350884", created.Isbn);
        Assert.Equal(3, created.TotalCopies);
        Assert.Equal(3, created.AvailableCopies);
    }

    [Fact]
    public async Task CT_I02_GetBooks_ShouldReturnBooksOrderedFromNewestToOldest()
    {
        await _client.PostAsJsonAsync(
            "/api/books",
            new CreateBookRequest("Primeiro Livro", "Autor A", "9780132350884", 1));

        await Task.Delay(15);

        await _client.PostAsJsonAsync(
            "/api/books",
            new CreateBookRequest("Segundo Livro", "Autor B", "9780321125217", 2));

        var response = await _client.GetAsync("/api/books");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var books = await response.Content.ReadFromJsonAsync<List<BookResponse>>();
        Assert.NotNull(books);
        Assert.Equal(2, books.Count);
        Assert.Equal("Segundo Livro", books[0].Title);
        Assert.Equal("Primeiro Livro", books[1].Title);
    }

    [Fact]
    public async Task CT_I03_GetBookById_ShouldReturnBookDetails()
    {
        var post = await _client.PostAsJsonAsync(
            "/api/books",
            new CreateBookRequest("Refactoring", "Martin Fowler", "9780134757599", 2));
        var created = await post.Content.ReadFromJsonAsync<BookResponse>();

        var response = await _client.GetAsync($"/api/books/{created!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fetched = await response.Content.ReadFromJsonAsync<BookResponse>();
        Assert.Equal(created.Id, fetched!.Id);
        Assert.Equal("Refactoring", fetched.Title);
    }

    [Fact]
    public async Task CT_I04_PutBook_ShouldUpdateBookKeepingSameIsbn()
    {
        var post = await _client.PostAsJsonAsync(
            "/api/books",
            new CreateBookRequest("Clean Code", "Robert Martin", "9780132350884", 2));
        var created = await post.Content.ReadFromJsonAsync<BookResponse>();

        var update = new UpdateBookRequest("Clean Code (2ª Ed)", "Robert C. Martin", "978-0-13-235088-4", 5);
        var response = await _client.PutAsJsonAsync($"/api/books/{created!.Id}", update);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<BookResponse>();
        Assert.Equal("Clean Code (2ª Ed)", updated!.Title);
        Assert.Equal(5, updated.TotalCopies);
        Assert.Equal(5, updated.AvailableCopies);
    }

    [Fact]
    public async Task CT_I05_DeleteBook_ShouldReturn204AndRemoveBook()
    {
        var post = await _client.PostAsJsonAsync(
            "/api/books",
            new CreateBookRequest("Livro Temporário", "Autor", "0132350882", 1));
        var created = await post.Content.ReadFromJsonAsync<BookResponse>();

        var deleteResponse = await _client.DeleteAsync($"/api/books/{created!.Id}");
        var getAfterDelete = await _client.GetAsync($"/api/books/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);
    }

    [Fact]
    public async Task CT_I06_PostBooks_ShouldReturn400ProblemDetails_WhenDataIsInvalid()
    {
        var invalidRequest = new CreateBookRequest("", "Autor", "9780132350884", 0);

        var response = await _client.PostAsJsonAsync("/api/books", invalidRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.False(string.IsNullOrWhiteSpace(problem.Detail));
    }

    [Fact]
    public async Task CT_I07_UnknownId_ShouldReturn404ProblemDetails_ForGetPutAndDelete()
    {
        var unknownId = Guid.NewGuid();
        var update = new UpdateBookRequest("Título", "Autor", "9780132350884", 1);

        var getResponse = await _client.GetAsync($"/api/books/{unknownId}");
        var putResponse = await _client.PutAsJsonAsync($"/api/books/{unknownId}", update);
        var deleteResponse = await _client.DeleteAsync($"/api/books/{unknownId}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, putResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);
        Assert.Equal("application/problem+json", getResponse.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CT_I08_PostBooks_ShouldReturn409Conflict_WhenNormalizedIsbnAlreadyExists()
    {
        await _client.PostAsJsonAsync(
            "/api/books",
            new CreateBookRequest("Clean Code", "Robert Martin", "9780132350884", 2));

        var duplicate = await _client.PostAsJsonAsync(
            "/api/books",
            new CreateBookRequest("Outro Título", "Outro Autor", "978-0-13-235088-4", 1));

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal("application/problem+json", duplicate.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task CT_I09_PutBook_ShouldReturn409ConflictAndKeepBookUnchanged_WhenIsbnBelongsToAnotherBook()
    {
        var postA = await _client.PostAsJsonAsync(
            "/api/books",
            new CreateBookRequest("Livro A", "Autor A", "9780132350884", 1));
        var postB = await _client.PostAsJsonAsync(
            "/api/books",
            new CreateBookRequest("Livro B", "Autor B", "9780321125217", 1));

        var bookA = await postA.Content.ReadFromJsonAsync<BookResponse>();
        var bookB = await postB.Content.ReadFromJsonAsync<BookResponse>();

        var conflict = await _client.PutAsJsonAsync(
            $"/api/books/{bookB!.Id}",
            new UpdateBookRequest("Livro B Editado", "Autor B", bookA!.Isbn, 3));

        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);

        var unchangedB = await _client.GetFromJsonAsync<BookResponse>($"/api/books/{bookB.Id}");
        Assert.Equal("Livro B", unchangedB!.Title);
        Assert.Equal(bookB.Isbn, unchangedB.Isbn);
    }

    [Fact]
    public async Task CT_I10_PostBooks_ShouldReturn400ProblemDetails_WhenJsonIsMalformed()
    {
        using var content = new StringContent("{ invalid json", Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/books", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("StackTrace", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CT_I11_GetBooks_ShouldReturnEmptyArray_WhenCatalogIsEmpty()
    {
        var response = await _client.GetAsync("/api/books");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var books = await response.Content.ReadFromJsonAsync<List<BookResponse>>();
        Assert.NotNull(books);
        Assert.Empty(books);
    }
}
