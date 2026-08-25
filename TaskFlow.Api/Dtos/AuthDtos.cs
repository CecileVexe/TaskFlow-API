using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.Dtos;

public record RegisterDto(
    [Required, EmailAddress] string Email,

    [Required, MinLength(6), MaxLength(100)]
    string Password,

    [Required, MaxLength(50)]
    string DisplayName
);

public record LoginDto(
    [Required, EmailAddress] string Email,

    [Required] string Password
);

public record AuthResponseDto(string Token, string Email, string DisplayName);