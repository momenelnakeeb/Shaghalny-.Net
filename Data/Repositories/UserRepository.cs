namespace ShaghalnyAPI.Data;
// Data/Repositories/UserRepository.cs
public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .Include(u => u.Company)
            .Include(u => u.CandidateProfile)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbSet.AnyAsync(u => u.Email == email);
    }

    public async Task<User?> GetUserWithCompanyAsync(Guid id)
    {
        return await _dbSet
            .Include(u => u.Company)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetUserWithCandidateProfileAsync(Guid id)
    {
        return await _dbSet
            .Include(u => u.CandidateProfile)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}
