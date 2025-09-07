// Controllers/BaseApiController.cs\

namespace ShaghalnyAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult HandleResponse<T>(ApiResponse<T> response)
    {
        if (response.Success)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    protected string GetCurrentUserId()
    {
        return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    }

    protected string GetCurrentUserEmail()
    {
        return User.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
    }

    protected UserRole GetCurrentUserRole()
    {
        var roleString = User.FindFirst(ClaimTypes.Role)?.Value;
        return Enum.TryParse<UserRole>(roleString, out var role) ? role : UserRole.Candidate;
    }

    protected Guid? GetCurrentCompanyId()
    {
        var companyIdString = User.FindFirst("CompanyId")?.Value;
        return Guid.TryParse(companyIdString, out var companyId) ? companyId : null;
    }
}
