namespace UserApi.DTOs;

public sealed record UserResponse(Guid Id, string Name, string Email, string Token);
