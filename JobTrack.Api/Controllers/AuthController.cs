using JobTrack.Api.DTOs;
using JobTrack.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JobTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ITokenService _tokenService;

    public AuthController(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
    }

    
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        
        var exists = await _userManager.FindByEmailAsync(dto.Email);
        if (exists != null)
            return BadRequest("Email already exists.");

        
        
        var user = new IdentityUser
        {
            UserName = dto.Email,
            Email = dto.Email
        };

        
        
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        
        if (!await _roleManager.RoleExistsAsync("User"))
            await _roleManager.CreateAsync(new IdentityRole("User"));

        if (!await _roleManager.RoleExistsAsync("Admin"))
            await _roleManager.CreateAsync(new IdentityRole("Admin"));

        
        await _userManager.AddToRoleAsync(user, "User");

        return Ok("Registered.");
    }

    
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return Unauthorized("Invalid credentials.");

        
        var passOk = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passOk)
            return Unauthorized("Invalid credentials.");

        
        var token = await _tokenService.CreateTokenAsync(user);

        return Ok(new
        {
            token
        });
    }
}
