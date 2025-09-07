namespace ShaghalnyAPI.DTOs.Job;
// DTOs/Job/JobDto.cs
public class JobDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public string Location { get; set; } = string.Empty;
    public JobType Type { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; }
    public JobStatus Status { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int MaxApplications { get; set; }
    public int ReceivedApplications { get; set; }
    public bool AcceptingApplications { get; set; }
    public List<string> Skills { get; set; } = new();
    public CompanyDto Company { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
