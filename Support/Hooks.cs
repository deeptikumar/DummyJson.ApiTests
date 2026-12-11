using System.Threading.Tasks;
using Microsoft.Playwright;
using Reqnroll;

namespace DummyJson.ApiTests.Support;

[Binding]
public sealed class Hooks
{
    private readonly ApiTestContext _testContext;
    private IPlaywright? _playwright;

    public Hooks(ApiTestContext testContext)
    {
        _testContext = testContext;
    }

    [BeforeScenario]
    public async Task CreateApiContext()
    {
        _playwright = await Playwright.CreateAsync();

        _testContext.Request = await _playwright.APIRequest.NewContextAsync(
            new APIRequestNewContextOptions
            {
                BaseURL = "https://dummyjson.com"
            }
          );
    }

    [AfterScenario]
    public async Task DisposeApiContext()
    {
        if (_testContext.Request is not null)
        {
            await _testContext.Request.DisposeAsync();
        }

        _playwright?.Dispose();
    }
}