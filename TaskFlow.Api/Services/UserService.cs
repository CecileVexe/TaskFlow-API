using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Dtos;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services;

public class UserService : IUserService
{
    private readonly UserManager<AppUser> _userManager;

    public UserService(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<List<UserSummaryDto>> GetAllAsync()
    {
        return await _userManager.Users
            .Select(u => new UserSummaryDto(u.Id, u.DisplayName, u.Email!))
            .ToListAsync();
    }
}