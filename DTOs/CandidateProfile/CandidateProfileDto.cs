// DTOs/CandidateProfile/CandidateProfileDto.cs
public class CandidateProfileDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public int YearsOfExperience { get; set; }
    public List<EducationDto> Education { get; set; } = new();
    public List<WorkExperienceDto> WorkExperience { get; set; } = new();
    public List<string> CertificationsAndAchievements { get; set; } = new();
    public string ResumeUrl { get; set; } = string.Empty;
    public string LinkedInProfile { get; set; } = string.Empty;
    public string GitHubProfile { get; set; } = string.Empty;
    public string PortfolioUrl { get; set; } = string.Empty;
    public decimal? ExpectedSalary { get; set; }
    public bool IsAvailableForWork { get; set; }
}
