using System.Text.Json;
using DummyJson.ApiTests.Models;
using DummyJson.ApiTests.Services;
using DummyJson.ApiTests.Support;
using NUnit.Framework;
using Reqnroll;
using System.IO;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class UsersStepDefinition
{
    private readonly ApiTestContext _testContext;

    public UsersStepDefinition(ApiTestContext testContext)
    {
        _testContext = testContext;
    }

    [When("I request users filtered by hair color {string}")]
    public async Task RequestUsersByHairColor(string hairColor)
    {
        var usersService = new UsersService(_testContext.Request!);
        _testContext.Response =
            await usersService.GetUsersByHairColorAsync(hairColor);
    }

    [Then("the response should report the red-haired user count")]
    public async Task ThenTheResponseShouldReportTheRedHairedUserCount()
    {
        var body = await _testContext.Response!.JsonAsync();
        Assert.That(body, Is.Not.Null);
        var expected = LoadExpectedUserData().RedHairCount;

        var responseBody = body!.Value;
        var users = responseBody.GetProperty("users");
        var total = responseBody.GetProperty("total").GetInt32();
        Assert.That(total, Is.EqualTo(expected));
        Assert.That(total, Is.EqualTo(users.GetArrayLength()));
    }

    [Then("every returned user should have red hair")]
    public async Task ThenEveryReturnedUserShouldHaveRedHair()
    {
        var responseBody = await _testContext.Response!.JsonAsync();
        Assert.That(responseBody, Is.Not.Null);

        var users = responseBody!.Value.GetProperty("users");

        Assert.That(users.GetArrayLength(), Is.GreaterThan(0));

        foreach (var user in users.EnumerateArray())
        {
            Assert.That(
                user.GetProperty("hair").GetProperty("color").GetString(),
                Is.EqualTo("Red"));
        }
    }

    [When("I create a new user")]
    public async Task WhenICreateANewUser()
    {
        var fixturePath = Path.Combine(
        AppContext.BaseDirectory,
        "TestData",
        "Users",
        "CreateUser.json");

        var requestJson = await File.ReadAllTextAsync(fixturePath);

        var newUser = JsonSerializer.Deserialize<UserCreateRequest>(
        requestJson,
        new JsonSerializerOptions(JsonSerializerDefaults.Web))
        ?? throw new InvalidOperationException(
            "Could not load the create-user fixture.");

        _testContext.UserRequest = newUser;

        var usersService = new UsersService(_testContext.Request!);
        _testContext.Response = await usersService.AddUserAsync(newUser);
    }

    [Then("the created user details should match the submitted details")]
    public async Task ThenTheCreatedUserDetailsShouldMatchTheSubmittedDetails()
    {
        var expected = _testContext.UserRequest!;
        var responseBody = await _testContext.Response!.JsonAsync();

        Assert.That(responseBody, Is.Not.Null);

        var user = responseBody!.Value;

        Assert.That(user.GetProperty("id").GetInt32(), Is.GreaterThan(0));
        Assert.That(user.GetProperty("firstName").GetString(), Is.EqualTo(expected.FirstName));
        Assert.That(user.GetProperty("lastName").GetString(), Is.EqualTo(expected.LastName));
        Assert.That(user.GetProperty("age").GetInt32(), Is.EqualTo(expected.Age));
        Assert.That(user.GetProperty("gender").GetString(), Is.EqualTo(expected.Gender));

        var hair = user.GetProperty("hair");
        Assert.That(hair.GetProperty("color").GetString(), Is.EqualTo(expected.Hair.Color));
        Assert.That(hair.GetProperty("type").GetString(), Is.EqualTo(expected.Hair.Type));

        var address = user.GetProperty("address");
        Assert.That(address.GetProperty("address").GetString(), Is.EqualTo(expected.Address.Address));
        Assert.That(address.GetProperty("city").GetString(), Is.EqualTo(expected.Address.City));
        Assert.That(address.GetProperty("state").GetString(), Is.EqualTo(expected.Address.State));
        Assert.That(address.GetProperty("stateCode").GetString(), Is.EqualTo(expected.Address.StateCode));
        Assert.That(address.GetProperty("postalCode").GetString(), Is.EqualTo(expected.Address.PostalCode));
        Assert.That(address.GetProperty("country").GetString(), Is.EqualTo(expected.Address.Country));

        var coordinates = address.GetProperty("coordinates");
        Assert.That(coordinates.GetProperty("lat").GetDouble(),
            Is.EqualTo(expected.Address.Coordinates.Lat).Within(0.000001));
        Assert.That(coordinates.GetProperty("lng").GetDouble(),
            Is.EqualTo(expected.Address.Coordinates.Lng).Within(0.000001));
    }

    private static ExpectedUserData LoadExpectedUserData()
    {
        var fixturePath = Path.Combine(
        AppContext.BaseDirectory,
        "TestData",
        "Users",
        "ExpectedUserCount.json");

        var json = File.ReadAllText(fixturePath);

        return JsonSerializer.Deserialize<ExpectedUserData>(
        json,
        new JsonSerializerOptions(JsonSerializerDefaults.Web))
        ?? throw new InvalidOperationException(
            "Could not load the expected-user fixture.");
    }
}