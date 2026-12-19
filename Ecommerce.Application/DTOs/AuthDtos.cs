namespace Ecommerce.Application.DTOs;

public record RegisterDto(
    string FullName,
    string Email,
    string Password
);

public record LoginDto(
    string Email,
    string Password
);

public record AuthResultDto(
    bool Succeeded,
    string? Token,
    IEnumerable<string> Errors
);