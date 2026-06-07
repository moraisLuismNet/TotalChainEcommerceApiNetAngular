using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;

    public AuthController(IUserService userService, ITokenService tokenService)
    {
        _userService = userService;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<UserDTO>>> Register([FromBody] UserRegisterDTO dto)
    {
        var user = await _userService.Add(dto);
        if (user == null)
            return BadRequest(new ApiResponse<UserDTO> { Success = false, Message = "User already exists", StatusCode = 400 });
        return CreatedAtAction(nameof(Register), new { email = user.Email }, new ApiResponse<UserDTO> { Success = true, Data = user, StatusCode = 201 });
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponseDTO>>> Login([FromBody] UserLoginDTO dto)
    {
        var loginResponse = await _userService.Login(dto);
        if (loginResponse == null)
            return Unauthorized(new ApiResponse<LoginResponseDTO> { Success = false, Message = "Invalid credentials", StatusCode = 401 });
        var tokenResponse = await _tokenService.GenerateToken(dto);
        return Ok(new ApiResponse<LoginResponseDTO> { Success = true, Data = tokenResponse, StatusCode = 200 });
    }
}
