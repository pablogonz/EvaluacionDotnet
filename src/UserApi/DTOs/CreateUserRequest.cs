using System.Text.Json.Serialization;

namespace UserApi.DTOs;

public sealed class CreateUserRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public List<PhoneRequest>? Phones { get; set; }
}

public sealed class PhoneRequest
{
    [JsonPropertyName("number")]
    public string Number { get; set; } = string.Empty;

    [JsonPropertyName("citycode")]
    public string CityCode { get; set; } = string.Empty;

    [JsonPropertyName("contrycode")]
    public string CountryCode { get; set; } = string.Empty;
}
