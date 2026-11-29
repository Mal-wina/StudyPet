using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using StudyPet.DTOs;
using StudyPet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace StudyPet.Controllers;

// Adapted from the course demo "Demo-react-10-authentication-frontend" by Baifan Zhou (ITPE3200, OsloMet)

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase 
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(UserManager<User> userManager, SignInManager<User> signInManager, IConfiguration configuration, ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        if (await _userManager.Users.AnyAsync(u => u.Nickname == registerDto.Username))
            return Conflict(new { message = "That nickname is already taken." });

        var user = new User
        {
            UserName = registerDto.Email,
            Email = registerDto.Email,
            Nickname = registerDto.Username,
            ProfilePicture = registerDto.ProfilePicture
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "User");
            _logger.LogInformation("[AuthController] user registered for {Email}", registerDto.Email);
            return Ok(new { Message = "User registered successfully" });
        }

        _logger.LogWarning("[AuthController] user registration failed for {Email}", registerDto.Email);
        return BadRequest(result.Errors);   
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);

        if (user != null && await _userManager.CheckPasswordAsync(user, loginDto.Password))
        {
            _logger.LogInformation("[AuthController] user authorised for {Email}", loginDto.Email);
            var token = await GenerateJwtTokenAsync(user);
            return Ok(new { Token = token });
        }

        _logger.LogWarning("[AuthController] user not authorised for {Email}", loginDto.Email);
        return Unauthorized(new { message = "Invalid email or password." });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        // For token-based authentication, logout is handled on the client side by clearing the token.
        await _signInManager.SignOutAsync(); // This is more for cookie-based auth, but doesn't hurt.
        _logger.LogInformation("[AuthController] user logged out");
        return Ok(new { Message = "Logout successful" });
    }

    private async Task<string> GenerateJwtTokenAsync(User user)
    {
        var jwtKey = _configuration["Jwt:Key"]; // The secret key used for the signature
        if (string.IsNullOrEmpty(jwtKey)) // Ensure the key is not null or empty
        {
            _logger.LogError("[AuthController] JWT key is missing from configuration."); 
            throw new InvalidOperationException("JWT key is missing from configuration."); 
        }
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),      
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new("nameid", user.Id),                          
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
        };
        foreach (var role in await _userManager.GetRolesAsync(user))
            claims.Add(new Claim("role", role));         

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(120), // Token expiration time set to 120 minutes
            signingCredentials: credentials); // Signing the token with the specified credentials

         _logger.LogInformation("[AuthController] JWT token created for {Email}", user.Email);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}