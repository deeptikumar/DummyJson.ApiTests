using System.Collections.Generic;
using System.Threading.Tasks;
using DummyJson.ApiTests.Models;
using Microsoft.Playwright;

namespace DummyJson.ApiTests.Services;

public sealed class UsersService
{
    private readonly IAPIRequestContext _request;

    public UsersService(IAPIRequestContext request)
    {
        _request = request;
    }

    public Task<IAPIResponse> GetUsersByHairColorAsync(string hairColor)
    {
        return _request.GetAsync(
            "/users/filter",
            new()
            {
                Params = new Dictionary<string, object>
                {
                    ["key"] = "hair.color",
                    ["value"] = hairColor
                }
            });
    }

    public Task<IAPIResponse> AddUserAsync(UserCreateRequest user)
    {
        return _request.PostAsync(
            "/users/add",
            new()
            {
                DataObject = new
                {
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    age = user.Age,
                    gender = user.Gender,
                    hair = new
                    {
                        color = user.Hair.Color,
                        type = user.Hair.Type
                    },
                    address = new
                    {
                        address = user.Address.Address,
                        city = user.Address.City,
                        state = user.Address.State,
                        stateCode = user.Address.StateCode,
                        postalCode = user.Address.PostalCode,
                        coordinates = new
                        {
                            lat = user.Address.Coordinates.Lat,
                            lng = user.Address.Coordinates.Lng
                        },
                        country = user.Address.Country
                    }
                }
            });
    }
}