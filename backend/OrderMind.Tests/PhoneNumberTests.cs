// File: backend/OrderMind.Tests/PhoneNumberTests.cs
// Owner: Mehreen

using OrderMind.Core.Common;
using Xunit;

namespace OrderMind.Tests;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("03001234567")]          // already clean
    [InlineData("0300-1234567")]         // dash
    [InlineData("0300 123 4567")]        // spaces
    [InlineData("+92 300 1234567")]      // international with +
    [InlineData("923001234567")]         // international without +
    [InlineData("0092 300 1234567")]     // international with 00
    [InlineData("3001234567")]           // without the first 0
    public void Normalize_AllFormats_GiveSameNumber(string input)
    {
        Assert.Equal("03001234567", PhoneNumber.Normalize(input));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345")]                // too short
    [InlineData("0421234567")]           // Lahore landline, not a mobile
    [InlineData("030012345678")]         // too long
    [InlineData("abc")]                  // no digits
    public void Normalize_InvalidNumbers_ReturnNull(string? input)
    {
        Assert.Null(PhoneNumber.Normalize(input));
    }

    [Fact]
    public void DigitsOnly_RemovesEverythingElse()
    {
        Assert.Equal("03001234567", PhoneNumber.DigitsOnly("+0300-123 4567"));
    }
}
