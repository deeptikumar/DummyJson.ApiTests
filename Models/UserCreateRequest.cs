namespace DummyJson.ApiTests.Models;

public sealed class UserCreateRequest
{
    public string FirstName { get; init; } = "";
    public string LastName { get; init; } = "";
    public int Age { get; init; }
    public string Gender { get; init; } = "";
    public UserHair Hair { get; init; } = new();
    public UserAddress Address { get; init; } = new();
}

public sealed class UserHair
{
    public string Color { get; init; } = "";
    public string Type { get; init; } = "";
}

public sealed class UserAddress
{
    public string Address { get; init; } = "";
    public string City { get; init; } = "";
    public string State { get; init; } = "";
    public string StateCode { get; init; } = "";
    public string PostalCode { get; init; } = "";
    public UserCoordinates Coordinates { get; init; } = new();
    public string Country { get; init; } = "";
}

public sealed class UserCoordinates
{
    public double Lat { get; init; }
    public double Lng { get; init; }
}