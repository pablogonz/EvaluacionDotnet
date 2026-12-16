namespace UserApi.Extensions;

public static class StringExtensions
{
    public static string NormalizeEmail(this string email) => email.Trim().ToLowerInvariant();
}
