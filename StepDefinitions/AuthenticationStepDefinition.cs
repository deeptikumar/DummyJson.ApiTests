using DummyJson.ApiTests.Services;
using DummyJson.ApiTests.Support;
using NUnit.Framework;
using Reqnroll;
using System.Text.Json;
using DummyJson.ApiTests.Models;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class AuthenticationStepDefinition
{
    private readonly ApiTestContext _testContext;

    public AuthenticationStepDefinition(ApiTestContext testContext)
    {
        _testContext = testContext;
    }

    [When("I authenticate with valid credentials")]
    public async Task AuthenticateWithValidCredentials()
    {
        var fixturePath = Path.Combine(
        AppContext.BaseDirectory,
        "TestData",
        "Auth",
        "LoginCredentials.json");

        var credentialsJson = await File.ReadAllTextAsync(fixturePath);

        var credentials = JsonSerializer.Deserialize<LoginCredentials>(
            credentialsJson,
            new JsonSerializerOptions(JsonSerializerDefaults.Web))
            ?? throw new InvalidOperationException(
                "Could not load the login credentials fixture.");

        Assert.That(credentials.Username, Is.Not.Null.And.Not.Empty,
            "The login fixture must contain a username.");
        Assert.That(credentials.Password, Is.Not.Null.And.Not.Empty,
            "The login fixture must contain a password.");

        var authService = new AuthService(_testContext.Request!);
        var response = await authService.LoginAsync(
            credentials.Username,
            credentials.Password);

        _testContext.Response = response;

        // Check the status before reading success-only fields so an API error
        // reports its HTTP status instead of a confusing missing-property error.
        Assert.That(response.Status, Is.EqualTo(200), "Login should succeed before its response is read.");

        var body = await response.JsonAsync();
        Assert.That(body, Is.Not.Null);

        var loginUser = body!.Value;

        _testContext.AccessToken =
            loginUser.GetProperty("accessToken").GetString();
        _testContext.LoginUserId =
            loginUser.GetProperty("id").GetInt32();
        _testContext.LoginFirstName =
            loginUser.GetProperty("firstName").GetString();
        _testContext.LoginLastName =
            loginUser.GetProperty("lastName").GetString();

        Assert.That(_testContext.AccessToken, Is.Not.Null.And.Not.Empty);
        Assert.That(_testContext.LoginUserId, Is.GreaterThan(0));
        Assert.That(_testContext.LoginFirstName, Is.Not.Null.And.Not.Empty);
        Assert.That(_testContext.LoginLastName, Is.Not.Null.And.Not.Empty);
    }

    [Then("the response status code should be {int}")]
    public void VerifyResponseStatusDescription(int expectedStatusCode)
    {
        Assert.That(_testContext.Response, Is.Not.Null);
        Assert.That(_testContext.Response!.Status, Is.EqualTo(expectedStatusCode));
    }

    [Then("the response body should contain the access token")]
    public void VerifyAccessTokenWasReturned()
    {
        Assert.That(
            string.IsNullOrWhiteSpace(_testContext.AccessToken),
            Is.False,
            "Expected the login response to contain an access token.");
    }

    [When("I request the current authenticated user")]
    public async Task WhenIRequestTheCurrentAuthenticatedUser()
    {
        if (string.IsNullOrWhiteSpace(_testContext.AccessToken))
        {
            throw new InvalidOperationException("Log in before requesting the current user.");
        }

        var authService = new AuthService(_testContext.Request!);
        _testContext.Response =
        await authService.GetCurrentUserAsync(_testContext.AccessToken);
    }

    [Then("the current user's ID, first name and last name should match the login response")]
    public async Task ThenTheCurrentUserSIDFirstNameAndLastNameShouldMatchTheLoginResponse()
    {
        var body = await _testContext.Response!.JsonAsync();
        Assert.That(body, Is.Not.Null);

        var currentUser = body!.Value;

        Assert.That(_testContext.LoginUserId, Is.Not.Null);
        Assert.That(_testContext.LoginFirstName, Is.Not.Null.And.Not.Empty);
        Assert.That(_testContext.LoginLastName, Is.Not.Null.And.Not.Empty);

        Assert.That(
            currentUser.GetProperty("id").GetInt32(),
            Is.EqualTo(_testContext.LoginUserId));

        Assert.That(
            currentUser.GetProperty("firstName").GetString(),
            Is.EqualTo(_testContext.LoginFirstName));

        Assert.That(
            currentUser.GetProperty("lastName").GetString(),
            Is.EqualTo(_testContext.LoginLastName));
    }
}
