
// Models/CandidateProfile.cs
namespace ShaghalnyAPI.Models;

public class CandidateProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Summary { get; set; } = string.Empty;
    public string Skills { get; set; } = string.Empty; // JSON array
    public int YearsOfExperience { get; set; } = 0;
    public string Education { get; set; } = string.Empty; // JSON array
    public string WorkExperience { get; set; } = string.Empty; // JSON array
    public string CertificationsAndAchievements { get; set; } = string.Empty; // JSON array
    public string ResumeUrl { get; set; } = string.Empty;
    public string LinkedInProfile { get; set; } = string.Empty;
    public string GitHubProfile { get; set; } = string.Empty;
    public string PortfolioUrl { get; set; } = string.Empty;
    public decimal? ExpectedSalary { get; set; }
    public bool IsAvailableForWork { get; set; } = true;
}