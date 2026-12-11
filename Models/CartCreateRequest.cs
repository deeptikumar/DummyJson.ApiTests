using System.Collections.Generic;

namespace DummyJson.ApiTests.Models;

public sealed class CartCreateRequest
{
    public int UserId { get; init; }
    public List<CartProductRequest> Products { get; init; } = new();
}

public sealed class CartProductRequest
{
    public int Id { get; init; }
    public int Quantity { get; init; }
}