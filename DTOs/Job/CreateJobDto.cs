namespace ShaghalnyAPI.DTOs.Job;
// DTOs/Job/CreateJobDto.cs
public class CreateJobDto
{
    [Required(ErrorMessage = "Job title is required")]
    [StringLength(200, ErrorMessage = "Job title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job description is required")]
    [StringLength(5000, ErrorMessage = "Job description cannot exceed 5000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job requirements are required")]
    [StringLength(3000, ErrorMessage = "Job requirements cannot exceed 3000 characters")]
    public string Requirements { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Minimum salary must be non-negative")]
    public decimal? MinSalary { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Maximum salary must be non-negative")]
    public decimal? MaxSalary { get; set; }

    [Required(ErrorMessage = "Location is required")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Job type is required")]
    public JobType Type { get; set; }

    [Required(ErrorMessage = "Experience level is required")]
    public ExperienceLevel ExperienceLevel { get; set; }

    public DateTime? ExpiresAt { get; set; }

    [Range(1, 1000, ErrorMessage = "Maximum applications must be between 1 and 1000")]
    public int MaxApplications { get; set; } = 100;

    public List<string> Skills { get; set; } = new();
}
