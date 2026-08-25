using Microsoft.AspNetCore.Identity;

namespace TaskFlow.Api.Models;

public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}