// Models/Company.cs
namespace ShaghalnyAPI.Models;

public class Company : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public CompanyStatus Status { get; set; } = CompanyStatus.Pending;
    public DateTime? SubscriptionEndDate { get; set; }
    public int JobPostingLimit { get; set; } = 5;
    public int UsedJobPostings { get; set; } = 0;

    // Navigation Properties
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}
