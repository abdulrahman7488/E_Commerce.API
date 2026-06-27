using E_Commerce.Application.DTOs;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly TokenService _tokenService;

    public AuthenticationController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        TokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
    }

    // POST /api/Authentication/Login
    [HttpPost("Login")]
    public async Task<ActionResult<UserDto>> Login([FromBody] LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if (user is null) return Unauthorized("Invalid email or password.");

        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
        if (!result.Succeeded) return Unauthorized("Invalid email or password.");

        return Ok(new UserDto
        {
            DisplayName = user.DisplayName,
            Email = user.Email!,
            Token = _tokenService.GenerateToken(user)
        });
    }

    // POST /api/Authentication/Register
    [HttpPost("Register")]
    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterDto registerDto)
    {
        if (await _userManager.FindByEmailAsync(registerDto.Email) is not null)
            return BadRequest("Email already exists.");

        var user = new ApplicationUser
        {
            DisplayName = registerDto.DisplayName,
            Email = registerDto.Email,
            UserName = registerDto.Email,
            PhoneNumber = registerDto.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        return Ok(new UserDto
        {
            DisplayName = user.DisplayName,
            Email = user.Email!,
            Token = _tokenService.GenerateToken(user)
        });
    }

    // GET /api/Authentication/emailexists?email=test@test.com
    [HttpGet("emailexists")]
    public async Task<ActionResult<bool>> EmailExists([FromQuery] string email)
        => Ok(await _userManager.FindByEmailAsync(email) is not null);

    // GET /api/Authentication/CurrentUser
    [Authorize]
    [HttpGet("CurrentUser")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var user = await _userManager.FindByEmailAsync(email!);
        if (user is null) return NotFound();

        return Ok(new UserDto
        {
            DisplayName = user.DisplayName,
            Email = user.Email!,
            Token = _tokenService.GenerateToken(user)
        });
    }

    // GET /api/Authentication/Address
    [Authorize]
    [HttpGet("Address")]
    public async Task<ActionResult<AddressDto>> GetUserAddress()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var user = await _userManager.FindByEmailAsync(email!);
        if (user?.Address is null) return NotFound();

        return Ok(new AddressDto
        {
            FirstName = user.Address.FirstName,
            LastName  = user.Address.LastName,
            Street    = user.Address.Street,
            City      = user.Address.City
        });
    }

    // PUT /api/Authentication/Address
    [Authorize]
    [HttpPut("Address")]
    public async Task<ActionResult<AddressDto>> UpdateUserAddress([FromBody] AddressDto addressDto)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var user = await _userManager.FindByEmailAsync(email!);
        if (user is null) return NotFound();

        user.Address = new Address
        {
            FirstName         = addressDto.FirstName,
            LastName          = addressDto.LastName,
            Street            = addressDto.Street,
            City              = addressDto.City,
            ApplicationUserId = user.Id
        };

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        return Ok(addressDto);
    }
}
