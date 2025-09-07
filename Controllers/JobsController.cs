namespace ShaghalnyAPI.Controllers;
// Controllers/JobsController.cs
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JobsController : BaseApiController
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetJobs([FromQuery] JobFilterDto filters, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _jobService.GetJobsAsync(filters, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetJob(Guid id)
    {
        var result = await _jobService.GetJobByIdAsync(id);
        if (result == null)
        {
            return NotFound("Job not found");
        }
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> CreateJob([FromBody] CreateJobDto createJobDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var companyId = GetCurrentCompanyId();
        if (!companyId.HasValue)
        {
            return BadRequest("Company ID is required");
        }

        var result = await _jobService.CreateJobAsync(createJobDto, companyId.Value, GetCurrentUserId());
        return HandleResponse(result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> UpdateJob(Guid id, [FromBody] UpdateJobDto updateJobDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _jobService.UpdateJobAsync(id, updateJobDto, GetCurrentUserId());
        return HandleResponse(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "CompanyAdmin,Developer")]
    public async Task<IActionResult> DeleteJob(Guid id)
    {
        var result = await _jobService.DeleteJobAsync(id, GetCurrentUserId());
        return HandleResponse(result);
    }

    [HttpPost("{id}/publish")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> PublishJob(Guid id)
    {
        var result = await _jobService.PublishJobAsync(id, GetCurrentUserId());
        return HandleResponse(result);
    }

    [HttpPost("{id}/pause")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> PauseJob(Guid id)
    {
        var result = await _jobService.PauseJobAsync(id, GetCurrentUserId());
        return HandleResponse(result);
    }

    [HttpPost("{id}/close")]
    [Authorize(Roles = "CompanyAdmin")]
    public async Task<IActionResult> CloseJob(Guid id)
    {
        var result = await _jobService.CloseJobAsync(id, GetCurrentUserId());
        return HandleResponse(result);
    }
}
