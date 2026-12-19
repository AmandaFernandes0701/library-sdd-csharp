using LibraryApi.Application;
using LibraryApi.Domain;
using LibraryApi.Endpoints;
using LibraryApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Biblioteca CPE — SDD API",
        Version = "v1",
        Description = "API educacional de Spec-Driven Development em C# (.NET 8)."
    });
});
builder.Services.AddProblemDetails();

// Injeção de dependências (camadas Application e Infrastructure)
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddScoped<BookService>();

var app = builder.Build();

// Middleware global: traduz exceções de domínio em RFC 7807 ProblemDetails (RNF-01)
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (DomainValidationException ex)
    {
        await Results.Problem(
            title: "Erro de validação",
            detail: ex.Message,
            statusCode: StatusCodes.Status400BadRequest).ExecuteAsync(context);
    }
    catch (DomainNotFoundException ex)
    {
        await Results.Problem(
            title: "Recurso não encontrado",
            detail: ex.Message,
            statusCode: StatusCodes.Status404NotFound).ExecuteAsync(context);
    }
    catch (DomainConflictException ex)
    {
        await Results.Problem(
            title: "Conflito",
            detail: ex.Message,
            statusCode: StatusCodes.Status409Conflict).ExecuteAsync(context);
    }
    catch (BadHttpRequestException)
    {
        await Results.Problem(
            title: "Requisição inválida",
            detail: "O corpo da requisição está ausente ou em formato JSON inválido.",
            statusCode: StatusCodes.Status400BadRequest).ExecuteAsync(context);
    }
    catch (Exception)
    {
        // Nunca vazar stack trace ou mensagem interna para o cliente (RNF-01)
        await Results.Problem(
            title: "Erro interno do servidor",
            detail: "Ocorreu um erro inesperado ao processar a solicitação.",
            statusCode: StatusCodes.Status500InternalServerError).ExecuteAsync(context);
    }
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Popula 5 livros de exemplo ao rodar localmente (ambiente "Testing" começa sempre limpo)
if (!app.Environment.IsEnvironment("Testing"))
{
    var bookRepository = app.Services.GetRequiredService<IBookRepository>();
    BookSeed.Seed(bookRepository);
}

app.MapGet("/", () => Results.Ok(new
{
    message = "Biblioteca CPE API no ar",
    docs = "/swagger"
})).ExcludeFromDescription();

app.MapBookEndpoints();

app.Run();

// Necessário para WebApplicationFactory<Program> nos testes de integração
public partial class Program;
