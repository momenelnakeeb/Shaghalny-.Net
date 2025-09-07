// Models/Job.cs
namespace ShaghalnyAPI.Models;

public class Job : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public string Location { get; set; } = string.Empty;
    public JobType Type { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Draft;
    public DateTime? PublishedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int MaxApplications { get; set; } = 100;
    public int ReceivedApplications { get; set; } = 0;
    public bool AcceptingApplications { get; set; } = true;
    public string Skills { get; set; } = string.Empty; // JSON array of skills

    // Navigation Properties
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}
