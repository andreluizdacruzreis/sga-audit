namespace SGA.Api.Authentication;

public sealed record LoginRequest(
    string Email,
    string Password
);

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAt,
    AuthenticatedUser User
);

public sealed record AuthenticatedUser(
    Guid Id,
    string FullName,
    string Email,
    string[] Roles,
    bool MustChangePassword = false
);