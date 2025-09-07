// Services/EmailService.cs
namespace ShaghalnyAPI.Services
{
    public class EmailService : IEmailService
    {
        public async Task<bool> TestAsync()
        {
            return await Task.FromResult(true);
        }
    }
}
