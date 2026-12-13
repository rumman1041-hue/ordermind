// File: backend/OrderMind.Tests/ProductSearchIndexTests.cs
// Owner: Mehreen
// No database needed: products are made in memory.

using OrderMind.Core.Entities;
using OrderMind.Infrastructure.Products;
using Xunit;

namespace OrderMind.Tests;

public class ProductSearchIndexTests
{
    private static Product MakeProduct(int id, string name, string? sku = null, string? aliases = null) => new()
    {
        Id = id,
        BusinessId = 1,
        Name = name,
        Sku = sku,
        Aliases = aliases,
        Unit = "bag",
        Price = 100m
    };

    private static readonly Product Cheeni = MakeProduct(1, "Cheeni 50kg", "CH-50", "cheeni, sugar, shakar");
    private static readonly Product Atta = MakeProduct(2, "Atta 20kg", "AT-20", "atta, flour");
    private static readonly Product Ghee = MakeProduct(3, "Ghee 5L");

    private static ProductSearchIndex MakeIndex() => new(new[] { Cheeni, Atta, Ghee });

    [Theory]
    [InlineData("Cheeni 50kg")]       // full name
    [InlineData("CHEENI 50KG")]       // capitals
    [InlineData("  cheeni   50kg ")]  // extra spaces (common in WhatsApp)
    [InlineData("ch-50")]             // SKU
    [InlineData("sugar")]             // alias
    [InlineData("Shakar")]            // alias with capital
    public void FindExact_AllWaysOfNamingCheeni_FindCheeni(string text)
    {
        Assert.Same(Cheeni, MakeIndex().FindExact(text));
    }

    [Theory]
    [InlineData("chee")]              // only part of a word: not EXACT
    [InlineData("daal")]              // no such product
    [InlineData("")]
    [InlineData("   ")]
    public void FindExact_NoExactMatch_ReturnsNull(string text)
    {
        Assert.Null(MakeIndex().FindExact(text));
    }

    [Fact]
    public void FindExact_SharedAlias_FirstProductKeepsIt()
    {
        Product brownSugar = MakeProduct(4, "Brown Sugar 1kg", aliases: "sugar");
        var index = new ProductSearchIndex(new[] { Cheeni, brownSugar });

        Assert.Same(Cheeni, index.FindExact("sugar"));          // Cheeni was added first
        Assert.Same(brownSugar, index.FindExact("brown sugar 1kg"));
    }

    [Fact]
    public void FindExact_ManyProducts_AllFound()
    {
        // 500 products force the HashTable to resize several times.
        var products = new Product[500];
        for (int i = 0; i < products.Length; i++)
            products[i] = MakeProduct(i + 1, $"Product {i}");

        var index = new ProductSearchIndex(products);

        for (int i = 0; i < products.Length; i++)
            Assert.Same(products[i], index.FindExact($"product {i}"));
    }

    [Theory]
    [InlineData("  Cheeni   50KG ", "cheeni 50kg")]
    [InlineData("ATTA", "atta")]
    [InlineData("ghee\t5L", "ghee 5l")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void Normalize_LowerCase_Trimmed_SingleSpaces(string? input, string expected)
    {
        Assert.Equal(expected, ProductSearchIndex.Normalize(input));
    }

    [Theory]
    [InlineData("chee", true)]        // part of name
    [InlineData("ch-", true)]         // part of SKU
    [InlineData("suga", true)]        // part of alias
    [InlineData("atta", false)]
    public void ContainsKey_ChecksNameSkuAndAliases(string key, bool expected)
    {
        Assert.Equal(expected, ProductSearchIndex.ContainsKey(Cheeni, key));
    }
}
