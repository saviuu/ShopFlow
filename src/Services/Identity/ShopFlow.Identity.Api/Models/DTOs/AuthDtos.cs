namespace ShopFlow.Identity.Api.Models.DTOs;

public record RegisterRequest(
    string FullName,
    string Email,
    string Password
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    Guid UserId,
    string Email,
    string FullName,
    string Token,
    DateTime ExpiresAt
);

public record UserProfile(
    Guid Id,
    string FullName,
    string Email,
    string Role,
    DateTime CreatedAt
);
