using LibraryApi.Domain;
using Xunit;

namespace LibraryApi.Tests.Unit;

/// <summary>
/// Testes unitários do Value Object Isbn — mapeados para CT-U01 a CT-U03 de RFC-001/tests.md.
/// </summary>
public sealed class IsbnTests
{
    [Fact]
    public void CT_U01_Create_ShouldNormalizeHyphensAndSpaces_WhenIsbnHas13Digits()
    {
        var isbn = Isbn.Create(" 978-0-13-235088-4 ");

        Assert.Equal("9780132350884", isbn.Value);
    }

    [Fact]
    public void CT_U02_Create_ShouldAcceptValid10DigitIsbn()
    {
        var isbn = Isbn.Create("0132350882");

        Assert.Equal("0132350882", isbn.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345")]
    [InlineData("978013235088X")]
    [InlineData("97801323508841")]
    public void CT_U03_Create_ShouldThrowDomainValidationException_WhenIsbnIsInvalid(string? rawIsbn)
    {
        Assert.Throws<DomainValidationException>(() => Isbn.Create(rawIsbn));
    }
}
