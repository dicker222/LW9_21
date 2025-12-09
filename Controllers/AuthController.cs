using Microsoft.AspNetCore.Mvc;
using task6.Models;
using task6.Services;

namespace task6.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;
    private readonly PasswordHasher _hasher;
    private readonly JwtService _jwt;

    public AuthController(UserService userService, PasswordHasher hasher, JwtService jwt)
    {
        _userService = userService;
        _hasher = hasher;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (await _userService.GetByEmailAsync(dto.Email) != null)
            return BadRequest("User already exists");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = _hasher.Hash(dto.Password),
            Role = Roles.User
        };

        await _userService.RegisterAsync(user);
        return Ok("User registered successfully");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _userService.GetByEmailAsync(dto.Email);
        if (user == null || !_hasher.Verify(dto.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials");

        var access = _jwt.GenerateAccessToken(user);
        var refresh = _jwt.GenerateRefreshToken();

        user.RefreshToken = refresh;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userService.UpdateAsync(user);

        return Ok(new TokenDto { AccessToken = access, RefreshToken = refresh });
    }
}