using TaskFlow.Api.Models;

public interface ITokenService
{
    string CreateToken(AppUser user);
}