using Microsoft.Playwright;
using DummyJson.ApiTests.Models;

namespace DummyJson.ApiTests.Support;

public sealed class ApiTestContext
{
    public IAPIRequestContext? Request { get; set; }
    public IAPIResponse? Response { get; set; }
    public string? AccessToken { get; set; }

    public int? LoginUserId { get; set; }
    public string? LoginFirstName { get; set; }
    public string? LoginLastName { get; set; }

    public UserCreateRequest? UserRequest { get; set; }

    public CartCreateRequest? CartRequest { get; set; }
    public int? ProductSkip { get; set; }
}
