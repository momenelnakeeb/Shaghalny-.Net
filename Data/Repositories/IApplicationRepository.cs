// ===== Data/Repositories/IApplicationRepository.cs =====
namespace ShaghalnyAPI.Data.Repositories;

public interface IApplicationRepository
{
    Task<IEnumerable<Application>> GetApplicationsAsync(int? userId = null, int? jobId = null);
    Task<Application?> GetApplicationByIdAsync(int id);
    Task<Application?> GetApplicationByUserAndJobAsync(int userId, int jobId);
    Task<Application> CreateApplicationAsync(Application application);
    Task<Application> UpdateApplicationAsync(Application application);
    Task<bool> DeleteApplicationAsync(int id);
}
