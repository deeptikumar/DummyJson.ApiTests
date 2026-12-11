using DummyJson.ApiTests.Models;
using Microsoft.Playwright;

namespace DummyJson.ApiTests.Services;

public sealed class CartService
{
    private readonly IAPIRequestContext _request;

    public CartService(IAPIRequestContext request)
    {
        _request = request;
    }

    public Task<IAPIResponse> AddCartAsync(CartCreateRequest cart)
    {
        return _request.PostAsync(
            "/carts/add",
            new()
            {
                DataObject = new
                {
                    userId = cart.UserId,
                    products = cart.Products.Select(product => new
                    {
                        id = product.Id,
                        quantity = product.Quantity
                    }).ToArray()
                }
            });
    }

    public Task<IAPIResponse> DeleteCartAsync(int cartId)
    {
        return _request.DeleteAsync($"/carts/{cartId}");
    }
}