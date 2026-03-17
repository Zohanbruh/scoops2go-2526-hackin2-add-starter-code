using api.Attributes;
using api.Dtos;
using api.Services.Provided;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("{id}")]
    [RequireAuth]
    public ActionResult<UserDTO> GetUserById(string id)
    {
        try
        {
            var user = _userService.GetUserById(id);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("{id}")]
    [RequireAuth]
    public ActionResult<UserDTO> UpdateUser(string id, [FromBody] UserDTO userDto)
    {
        try
        {
            var currentUserId = (string?)HttpContext.Items["UserId"];
            
            // Only allow users to update their own details
            if (currentUserId != id)
            {
                return Forbid();
            }

            var updatedUser = _userService.UpdateUser(id, userDto);
            return Ok(updatedUser);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
