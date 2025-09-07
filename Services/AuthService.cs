// Services/AuthService.cs
namespace ShaghalnyAPI.Services
{
    public class AuthService : IAuthService
    {
        public async Task<string> TestAsync()
        {
            return await Task.FromResult("Auth service is working!");
        }
    }
}
