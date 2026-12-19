using LibraryApi.Application;

namespace LibraryApi.Endpoints;

/// <summary>
/// Endpoints HTTP da entidade Book (RFC-001).
/// Responsabilidade única: receber a requisição, delegar ao BookService e traduzir a resposta HTTP.
/// </summary>
public static class BookEndpoints
{
    public static IEndpointRouteBuilder MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/books").WithTags("Books");

        group.MapGet("/", (BookService service) =>
        {
            var books = service.GetAll();
            return Results.Ok(books);
        })
        .WithName("GetAllBooks")
        .Produces<IReadOnlyList<BookResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", (Guid id, BookService service) =>
        {
            var book = service.GetById(id);
            return Results.Ok(book);
        })
        .WithName("GetBookById")
        .Produces<BookResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", (CreateBookRequest request, BookService service) =>
        {
            var created = service.Create(request);
            return Results.Created($"/api/books/{created.Id}", created);
        })
        .WithName("CreateBook")
        .Produces<BookResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", (Guid id, UpdateBookRequest request, BookService service) =>
        {
            var updated = service.Update(id, request);
            return Results.Ok(updated);
        })
        .WithName("UpdateBook")
        .Produces<BookResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:guid}", (Guid id, BookService service) =>
        {
            service.Delete(id);
            return Results.NoContent();
        })
        .WithName("DeleteBook")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
