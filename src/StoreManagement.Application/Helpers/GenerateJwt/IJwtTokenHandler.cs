using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.Helpers.GenerateJwt;

public interface IJwtTokenHandler
{
    string GenerateAccessToken(Employee user, string sessionToken);
    string GenerateAccessToken(Admin user, string sessionToken);
    string GenerateAccessToken(User user, string sessionToken);
    string GenerateRefreshToken();
}