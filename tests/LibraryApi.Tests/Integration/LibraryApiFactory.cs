using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LibraryApi.Tests.Integration;

/// <summary>
/// Sobe a LibraryApi em memória no ambiente "Testing" (repositório sempre vazio e isolado).
/// </summary>
public sealed class LibraryApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }
}
