// Services/JwtService.cs
namespace ShaghalnyAPI.Services
{
    public class JwtService : IJwtService
    {
        public async Task<string> TestAsync()
        {
            return await Task.FromResult("JWT service is working!");
        }
    }
}
