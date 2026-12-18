using AutoMapper;
using Book_Tracker.BL.Entities.Users;
using Book_Tracker.BL.Entities.Users.Entities;
using Book_Tracker.Server.Controllers.User.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Book_Tracker.Server.Controllers.User;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserProvider _userProvider;
    private readonly IUserManager _userManager;
    private readonly IMapper _mapper;
    private readonly ILogger<UserController> _logger;

    public UserController(
        IUserProvider userProvider,
        IUserManager userManager,
        IMapper mapper,
        ILogger<UserController> logger)
    {
        _userProvider = userProvider;
        _userManager = userManager;
        _mapper = mapper;
        _logger = logger;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("GetAllUsers")]
    public IActionResult GetAllUsers()
    {
        var users = _userProvider.GetUsers();
        return Ok(new UsersListResponse { Users = users.ToList() });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("GetFilteredUsers")]
    public IActionResult GetFilteredUsers([FromQuery] UsersFilter filter)
    {
        var users = _userProvider.GetUsers(_mapper.Map<UserModelFilter>(filter));
        return Ok(new UsersListResponse { Users = users.ToList() });
    }

    [Authorize]
    [HttpGet("GetUserInfo/{id:guid}")]
    public IActionResult GetUserInfo([FromRoute] Guid id)
    {
        try
        {
            return Ok(_userProvider.GetUserInfo(id));
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "User {Id} not found", id);
            return NotFound(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("CreateUser")]
    public IActionResult CreateUser([FromBody] CreateUserRequest request)
    {
        try
        {
            var user = _userManager.CreateUser(_mapper.Map<CreateUserModel>(request));
            return CreatedAtAction(nameof(GetUserInfo), new { id = user.Id }, user);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to create user");
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpPut("UpdateUser/{id:guid}")]
    public IActionResult UpdateUser([FromRoute] Guid id, [FromBody] UpdateUserRequest request)
    {
        try
        {
            var user = _userManager.UpdateUser(id, _mapper.Map<UpdateUserModel>(request));
            return Ok(user);
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to update user {Id}", id);
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("DeleteUser/{id:guid}")]
    public IActionResult DeleteUser([FromRoute] Guid id)
    {
        try
        {
            _userManager.DeleteUser(id);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Failed to delete user {Id}", id);
            return BadRequest(ex.Message);
        }
    }
}
