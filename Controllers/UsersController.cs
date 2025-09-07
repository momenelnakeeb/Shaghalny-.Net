namespace ShaghalnyAPI.Controllers;
// Controllers/UsersController.cs
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : BaseApiController
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = Guid.Parse(GetCurrentUserId());
        var result = await _userService.GetUserProfileAsync(userId);

        if (result == null)
        {
            return NotFound("User not found");
        }

        return Ok(result);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileDto profileDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = Guid.Parse(GetCurrentUserId());
        var result = await _userService.UpdateUserProfileAsync(userId, profileDto);
        return HandleResponse(result);
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = Guid.Parse(GetCurrentUserId());
        var result = await _userService.ChangePasswordAsync(userId, changePasswordDto);
        return HandleResponse(result);
    }

    [HttpPost("enable-2fa")]
    public async Task<IActionResult> EnableTwoFactor()
    {
        var userId = Guid.Parse(GetCurrentUserId());
        var result = await _userService.EnableTwoFactorAsync(userId);
        return HandleResponse(result);
    }

    [HttpPost("disable-2fa")]
    public async Task<IActionResult> DisableTwoFactor()
    {
        var userId = Guid.Parse(GetCurrentUserId());
        var result = await _userService.DisableTwoFactorAsync(userId);
        return HandleResponse(result);
    }

    [HttpGet]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _userService.GetAllUsersAsync(page, pageSize);
        return Ok(result);
    }

    [HttpPut("{id}/activate")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> ActivateUser(Guid id)
    {
        var result = await _userService.ActivateUserAsync(id);
        return HandleResponse(result);
    }

    [HttpPut("{id}/deactivate")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> DeactivateUser(Guid id)
    {
        var result = await _userService.DeactivateUserAsync(id);
        return HandleResponse(result);
    }
}
