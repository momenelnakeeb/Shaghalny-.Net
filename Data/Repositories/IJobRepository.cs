// ===== Data/Repositories/IJobRepository.cs =====
namespace ShaghalnyAPI.Data.Repositories;

public interface IJobRepository
{
    Task<IEnumerable<Job>> GetJobsAsync(JobFilterDto? filter = null);
    Task<Job?> GetJobByIdAsync(int id);
    Task<IEnumerable<Job>> GetJobsByUserAsync(int userId);
    Task<Job> CreateJobAsync(Job job);
    Task<Job> UpdateJobAsync(Job job);
    Task<bool> DeleteJobAsync(int id);
}