using System.Security.Claims;
using FlowerShop.Models;
using FlowerShop.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class AuthApiController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthApiController(IAuthService authService)
    {
        _authService = authService;
    }

    public class ApiLoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] ApiLoginRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                success = false,
                error = new
                {
                    message = "Email and password are required.",
                    code = ApiErrorCodes.VALIDATION_ERROR,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        var result = await _authService.LoginAsync(request.Email, request.Password);
        if (!result.Success || result.User == null)
        {
            return StatusCode(StatusCodes.Status401Unauthorized, new
            {
                success = false,
                error = new
                {
                    message = result.ErrorMessage ?? "Invalid email or password.",
                    code = ApiErrorCodes.INVALID_CREDENTIALS,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        var user = result.User;
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("Username", user.Username);
        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetString("UserRole", user.Role.ToString());

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return Ok(new
        {
            success = true,
            data = new
            {
                id = user.Id,
                username = user.Username,
                email = user.Email,
                role = user.Role.ToString()
            }
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { success = true, data = true });
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        await HttpContext.Session.LoadAsync();
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return StatusCode(StatusCodes.Status401Unauthorized, new
            {
                success = false,
                error = new
                {
                    message = "Not authenticated.",
                    code = ApiErrorCodes.UNAUTHORIZED,
                    timestamp = DateTime.UtcNow
                }
            });
        }

        return Ok(new
        {
            success = true,
            data = new
            {
                id = userId.Value,
                username = HttpContext.Session.GetString("Username"),
                email = HttpContext.Session.GetString("UserEmail"),
                role = HttpContext.Session.GetString("UserRole")
            }
        });
    }
}
