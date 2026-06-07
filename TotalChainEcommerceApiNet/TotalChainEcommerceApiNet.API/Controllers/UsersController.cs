using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<UserDTO>>>> GetAll()
    {
        var users = await _userService.GetAll();
        return Ok(new ApiResponse<IEnumerable<UserDTO>> { Success = true, Data = users, StatusCode = 200 });
    }

    [HttpDelete("{email}")]
    public async Task<ActionResult<ApiResponse<UserDTO>>> Delete(string email)
    {
        var user = await _userService.Delete(email);
        if (user == null)
            return NotFound(new ApiResponse<UserDTO> { Success = false, Message = "User not found", StatusCode = 404 });
        return Ok(new ApiResponse<UserDTO> { Success = true, Data = user, StatusCode = 200 });
    }
}
