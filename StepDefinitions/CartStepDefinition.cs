using System.IO;
using System.Linq;
using System.Text.Json;
using DummyJson.ApiTests.Models;
using DummyJson.ApiTests.Services;
using DummyJson.ApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class CartStepDefinitions
{
    private readonly ApiTestContext _testContext;

    public CartStepDefinitions(ApiTestContext testContext)
    {
        _testContext = testContext;
    }

    [When("I add five products to a cart")]
    public async Task AddFiveProductsToCart()
    {
        var fixturePath = Path.Combine(
            AppContext.BaseDirectory,
            "TestData",
            "Carts",
            "AddCart.json");

        var json = await File.ReadAllTextAsync(fixturePath);

        var cart = JsonSerializer.Deserialize<CartCreateRequest>(
            json,
            new JsonSerializerOptions(JsonSerializerDefaults.Web))
            ?? throw new InvalidOperationException("Could not load the cart fixture.");

        Assert.That(cart.UserId, Is.GreaterThan(0), "The cart fixture must have a positive user ID.");
        Assert.That(cart.Products, Has.Count.EqualTo(5), "The cart fixture must contain exactly five products.");
        Assert.That(cart.Products.All(product => product.Id > 0), Is.True,
            "Every cart product must have a positive product ID.");
        Assert.That(cart.Products.Select(product => product.Id).Distinct().Count(),
            Is.EqualTo(cart.Products.Count), "The cart fixture must not contain duplicate product IDs.");
        Assert.That(cart.Products.All(product => product.Quantity > 0), Is.True,
            "Every cart product must have a positive quantity.");

        _testContext.CartRequest = cart;

        var service = new CartService(_testContext.Request!);
        _testContext.Response = await service.AddCartAsync(cart);
    }

    [Then("the response should contain all five requested products")]
    public async Task VerifyRequestedProductsWereAdded()
    {
        var body = await _testContext.Response!.JsonAsync();
        var cart = body!.Value;
        var products = cart.GetProperty("products");

        Assert.That(products.GetArrayLength(), Is.EqualTo(5));
        Assert.That(cart.GetProperty("totalProducts").GetInt32(), Is.EqualTo(5));

        var requestedIds = _testContext.CartRequest!.Products
            .Select(product => product.Id)
            .OrderBy(id => id)
            .ToArray();

        var returnedProducts = products.EnumerateArray().ToArray();
        var returnedIds = returnedProducts
            .Select(product => product.GetProperty("id").GetInt32())
            .OrderBy(id => id)
            .ToArray();

        Assert.That(returnedIds, Is.EquivalentTo(requestedIds));

        var requestedQuantities = _testContext.CartRequest.Products
            .ToDictionary(product => product.Id, product => product.Quantity);

        foreach (var product in returnedProducts)
        {
            var productId = product.GetProperty("id").GetInt32();
            Assert.That(
                product.GetProperty("quantity").GetInt32(),
                Is.EqualTo(requestedQuantities[productId]),
                $"Product {productId} should have the requested quantity.");
        }

        var expectedTotalQuantity = _testContext.CartRequest.Products.Sum(product => product.Quantity);
        Assert.That(
            cart.GetProperty("totalQuantity").GetInt32(),
            Is.EqualTo(expectedTotalQuantity));
    }

    [Then("the aggregate discount percentage should match the product discounts")]
    public async Task VerifyAggregateDiscountPercentage()
    {
        var body = await _testContext.Response!.JsonAsync();
        Assert.That(body, Is.Not.Null);

        var cart = body!.Value;
        var products = cart.GetProperty("products")
            .EnumerateArray()
            .ToArray();

        var cartTotal = cart.GetProperty("total").GetDecimal();
        var cartDiscountedTotal = cart.GetProperty("discountedTotal").GetDecimal();

        Assert.That(cartTotal, Is.GreaterThan(0m));
        Assert.That(cartDiscountedTotal, Is.InRange(0m, cartTotal));

        var expectedProductTotals = 0m;
        var expectedDiscountedTotal = 0m;

        foreach (var product in products)
        {
            var productTotal = product.GetProperty("total").GetDecimal();
            var discountPercentage = product.GetProperty("discountPercentage").GetDecimal();
            var discountedPrice = product.GetProperty("discountedPrice").GetDecimal();

            Assert.That(productTotal, Is.GreaterThan(0m), "Each product total should be positive.");
            Assert.That(discountPercentage, Is.InRange(0m, 100m));

            var expectedProductDiscountedPrice = Math.Round(
                productTotal * (1m - discountPercentage / 100m),
                0,
                MidpointRounding.AwayFromZero);

            Assert.That(
                discountedPrice,
                Is.EqualTo(expectedProductDiscountedPrice).Within(0.01m),
                "Each product's discounted price should reflect its discount percentage and rounding.");

            expectedProductTotals += productTotal;
            expectedDiscountedTotal += expectedProductDiscountedPrice;
        }

        Assert.That(
            cartTotal,
            Is.EqualTo(expectedProductTotals).Within(0.01m),
            "The cart total should equal the sum of the product totals.");

        Assert.That(
            cartDiscountedTotal,
            Is.EqualTo(expectedDiscountedTotal).Within(0.01m),
            "The cart discounted total should equal the sum of the rounded product discounted prices.");

        var responseDiscountPercentage =
            (cartTotal - cartDiscountedTotal) / cartTotal * 100m;
        var expectedDiscountPercentage =
            (expectedProductTotals - expectedDiscountedTotal) / expectedProductTotals * 100m;

        Assert.That(
            responseDiscountPercentage,
            Is.EqualTo(expectedDiscountPercentage).Within(0.1m),
            "The aggregate discount percentage calculated from the cart totals should match the percentage derived from the rounded product discounted totals.");
    }

    [When("I delete cart {int}")]
    public async Task DeleteCart(int cartId)
    {
        var service = new CartService(_testContext.Request!);
        _testContext.Response = await service.DeleteCartAsync(cartId);
    }

    [Then("the cart response should confirm deletion for cart {int}")]
    public async Task VerifyCartWasDeleted(int expectedCartId)
    {
        var body = await _testContext.Response!.JsonAsync();
        var cart = body!.Value;

        Assert.That(cart.GetProperty("id").GetInt32(),Is.EqualTo(expectedCartId));
        Assert.That(cart.GetProperty("isDeleted").GetBoolean(), Is.True);
        var deletedOn = cart.GetProperty("deletedOn").GetString();
        Assert.That(deletedOn, Is.Not.Null.And.Not.Empty);
        Assert.That(
            DateTimeOffset.TryParse(deletedOn, out _),
            Is.True,
            "deletedOn should contain a valid date and time.");
    }
}
