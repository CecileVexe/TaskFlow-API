using TaskFlow.Api.Dtos;

namespace TaskFlow.Api.Services;

public interface IUserService
{
    Task<List<UserSummaryDto>> GetAllAsync();
}