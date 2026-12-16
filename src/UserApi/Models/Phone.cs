namespace UserApi.Models;

public class Phone
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string CityCode { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;

    public Guid UserId { get; set; }
    public User? User { get; set; }
}
