// Controllers/ApplicationsController.cs
namespace ShaghalnyAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApplicationsController : BaseApiController
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    [HttpPost]
    [Authorize(Roles = "Candidate")]
    public async Task<IActionResult> ApplyForJob([FromBody] CreateApplicationDto applicationDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var candidateId = Guid.Parse(GetCurrentUserId());
        var result = await _applicationService.CreateApplicationAsync(applicationDto, candidateId);
        return HandleResponse(result);
    }

    [HttpGet("my-applications")]
    [Authorize(Roles = "Candidate")]
    public async Task<IActionResult> GetMyApplications([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var candidateId = Guid.Parse(GetCurrentUserId());
        var result = await _applicationService.GetCandidateApplicationsAsync(candidateId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("job/{jobId}")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> GetJobApplications(Guid jobId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _applicationService.GetJobApplicationsAsync(jobId, page, pageSize);
        return Ok(result);
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> UpdateApplicationStatus(Guid id, [FromBody] UpdateApplicationStatusDto statusDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _applicationService.UpdateApplicationStatusAsync(id, statusDto, GetCurrentUserId());
        return HandleResponse(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetApplication(Guid id)
    {
        var result = await _applicationService.GetApplicationByIdAsync(id);
        if (result == null)
        {
            return NotFound("Application not found");
        }

        // Check if user has permission to view this application
        var currentUserId = GetCurrentUserId();
        var currentUserRole = GetCurrentUserRole();

        if (currentUserRole != UserRole.Developer &&
            result.CandidateId.ToString() != currentUserId)
        {
            return Forbid();
        }

        return Ok(result);
    }
}
