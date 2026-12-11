using System.Linq;
using System.Text.Json;
using DummyJson.ApiTests.Models;
using DummyJson.ApiTests.Services;
using DummyJson.ApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class ProductStepDefinitions
{
    private readonly ApiTestContext _testContext;

    public ProductStepDefinitions(ApiTestContext testContext)
    {
        _testContext = testContext;
    }

    [When("I search products for {string}")]
    public async Task SearchProducts(string query)
    {
        var service = new ProductService(_testContext.Request!);

        _testContext.Response =
            await service.SearchProductsAsync(query);
    }

    [Then("the iPhone 13 Pro price should match the expected data")]
    public async Task VerifyIPhonePrice()
    {
        var expected = LoadExpectedProducts().Iphone13Pro;
        var body = await _testContext.Response!.JsonAsync();
        var product = FindProduct(body!.Value, expected.Title);

        Assert.That(product.GetProperty("id").GetInt32(), Is.EqualTo(expected.Id));
        Assert.That(product.GetProperty("title").GetString(), Is.EqualTo(expected.Title));
        Assert.That(product.GetProperty("price").GetDecimal(), Is.EqualTo(expected.Price));
    }

    [When("I request product number {int} using pagination")]
    public async Task RequestFifteenthProduct(int position)
    {
        Assert.That(position, Is.GreaterThan(0), "Product positions are one-based and must be positive.");
        var skip = position - 1;
        _testContext.ProductSkip = skip;

        var service = new ProductService(_testContext.Request!);

        _testContext.Response =
            await service.GetProductsPageAsync(limit: 1, skip: skip);
    }

    [Then("the response should contain only one product")]
    public async Task VerifyOnlyOneProductWasReturned()
    {
        var body = await _testContext.Response!.JsonAsync();
        Assert.That(body, Is.Not.Null);
        var response = body!.Value;
        var products = response.GetProperty("products");

        Assert.That(products.GetArrayLength(), Is.EqualTo(1));
        Assert.That(response.GetProperty("limit").GetInt32(), Is.EqualTo(1));
        Assert.That(response.GetProperty("skip").GetInt32(), Is.EqualTo(_testContext.ProductSkip));
    }

    [Then("the 15th product ID, title and price should match the expected data")]
    public async Task VerifyFifteenthProductDetails()
    {
        var expected = LoadExpectedProducts().FifteenthProduct;
        var body = await _testContext.Response!.JsonAsync();
        var products = body!.Value.GetProperty("products");

        var product = products[0];

        Assert.That(product.GetProperty("id").GetInt32(), Is.EqualTo(expected.Id));
        Assert.That(product.GetProperty("title").GetString(), Is.EqualTo(expected.Title));
        Assert.That(product.GetProperty("price").GetDecimal(), Is.EqualTo(expected.Price));
    }

    [When("I update the title of product {int} to {string}")]
    public async Task UpdateProductTitle(int productId,string updatedTitle)
    {
        
        var service = new ProductService(_testContext.Request!);
        _testContext.Response = await service.UpdateProductTitleAsync(
            productId,
            updatedTitle);
    }

    [Then("the returned product {int} title should match {string}")]
    public async Task VerifyUpdatedProductTitle(int expectedProductId, string expectedTitle)
    {
        var body = await _testContext.Response!.JsonAsync();
        var product = body!.Value;        
        Assert.That(
        product.GetProperty("id").GetInt32(),
        Is.EqualTo(expectedProductId));

        Assert.That(
        product.GetProperty("title").GetString(),
        Is.EqualTo(expectedTitle));
    }

    private static JsonElement FindProduct(JsonElement body, string title)
    {
        return body.GetProperty("products")
            .EnumerateArray()
            .Single(product =>
                product.GetProperty("title").GetString() == title);
    }

    private static ExpectedProducts LoadExpectedProducts()
    {
        var fixturePath = Path.Combine(
            AppContext.BaseDirectory,
            "TestData",
            "Products",
            "ExpectedProducts.json");

        var json = File.ReadAllText(fixturePath);

        return JsonSerializer.Deserialize<ExpectedProducts>(
            json,
        new JsonSerializerOptions(JsonSerializerDefaults.Web))
        ?? throw new InvalidOperationException(
            "Could not load the expected-products fixture.");
    }
}
