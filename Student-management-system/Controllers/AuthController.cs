using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Student_management_system.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Student_management_system.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IOptions<JwtSettings> jwtOptions, ILogger<AuthController> logger)
    {
        _jwtSettings = jwtOptions.Value;
        _logger = logger;
    }

    /// <summary>
    /// Login endpoint - returns JWT token
    /// </summary>
    /// <param name="request">Login credentials (email and password)</param>
    /// <returns>JWT Token</returns>
    [HttpPost("login")]
    public ActionResult<object> Login([FromBody] LoginRequest request)
    {
        _logger.LogInformation($"Login attempt for {request?.Email}");

        // Validate request
        if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { message = "Email and password are required" });
        }

        try
        {
            // Validate credentials (you should check against your database)
            // For demo purposes, we're accepting any non-empty credentials
            // In production, validate against your Users table

            if (request.Email == "admin@example.com" && request.Password == "password123")
            {
                var token = GenerateJwtToken(request.Email);
                return Ok(new { token, message = "Login successful", expiresIn = _jwtSettings.ExpirationMinutes * 60 });
            }
            else
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating JWT token");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Error generating token" });
        }
    }

    private string GenerateJwtToken(string email = "user@example.com")
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, email),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, email.Split('@')[0]),
            new Claim("role", "user")
        };

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
