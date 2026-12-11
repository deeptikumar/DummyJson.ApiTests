using Microsoft.Playwright;

namespace DummyJson.ApiTests.Services;

public sealed class AuthService
{
    private readonly IAPIRequestContext _request;

    public AuthService(IAPIRequestContext request)
    {
        _request = request;
    }

    public Task<IAPIResponse> LoginAsync(string username, string password)
    {
        return _request.PostAsync(
            "/auth/login",
            new()
            {
                DataObject = new { username, password }
            });
    }

    public Task<IAPIResponse> GetCurrentUserAsync(string accessToken)
    {
        return _request.GetAsync(
            "/auth/me",
            new()
            {
                Headers = new Dictionary<string, string>
                {
                    ["Authorization"] = $"Bearer {accessToken}"
                }
            });
    }
}