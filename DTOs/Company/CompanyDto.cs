// DTOs/Company/CompanyDto.cs
public class CompanyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public CompanyStatus Status { get; set; }
    public DateTime? SubscriptionEndDate { get; set; }
    public int JobPostingLimit { get; set; }
    public int UsedJobPostings { get; set; }
}
