namespace ShaghalnyAPI.DTOs.Application;
// DTOs / Application / CreateApplicationDto.cs
public class CreateApplicationDto
{
    [Required(ErrorMessage = "Job ID is required")]
    public Guid JobId { get; set; }

    [StringLength(2000, ErrorMessage = "Cover letter cannot exceed 2000 characters")]
    public string CoverLetter { get; set; } = string.Empty;
}
