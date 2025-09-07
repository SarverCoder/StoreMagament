namespace StoreManagement.Application.Services;

public interface ISmsTokenService
{
    Task<string> GetValidTokenAsync();
    Task<string> RefreshTokenAsync();
    void ClearToken();
}