namespace ShaghalnyAPI.DTOs.Application;
// DTOs/Application/ApplicationDto.cs
public class ApplicationDto
{
    public Guid Id { get; set; }
    public Guid CandidateId { get; set; }
    public UserDto Candidate { get; set; } = null!;
    public Guid JobId { get; set; }
    public JobDto Job { get; set; } = null!;
    public string CoverLetter { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; }
    public string? ReviewNotes { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
