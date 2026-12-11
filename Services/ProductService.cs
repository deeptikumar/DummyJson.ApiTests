using Microsoft.Playwright;

namespace DummyJson.ApiTests.Services;

public sealed class ProductService
{
    private readonly IAPIRequestContext _request;

    public ProductService(IAPIRequestContext request)
    {
        _request = request;
    }

    public Task<IAPIResponse> SearchProductsAsync(string query)
    {
        return _request.GetAsync(
            "/products/search",
            new()
            {
                Params = new Dictionary<string, object>
                {
                    ["q"] = query
                }
            });
    }

    public Task<IAPIResponse> GetProductsPageAsync(int limit, int skip)
    {
        return _request.GetAsync(
            "/products",
            new()
            {
                Params = new Dictionary<string, object>
                {
                    ["limit"] = limit,
                    ["skip"] = skip
                }
            });
    }

    public Task<IAPIResponse> UpdateProductTitleAsync(int id, string title)
    {
        return _request.PatchAsync(
            $"/products/{id}",
            new()
            {
                DataObject = new { title }
            });
    }
}