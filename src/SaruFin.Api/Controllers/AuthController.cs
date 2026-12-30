using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using SaruFin.Infrastructure.Identity;
using RegisterRequest = SaruFin.Application.DTOs.RegisterRequest;

namespace SaruFin.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var user = new ApplicationUser()
        {
            Name = request.Name,
            Email = request.Email,
            UserName = request.Email
        };

        var result = await users.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);
            
        return Created("/auth/me", new { user.Id, user.Name, user.AvatarUrl });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await signIn.PasswordSignInAsync(request.Email, request.Password, isPersistent: false, lockoutOnFailure: true);

        if (!result.Succeeded)
            return Unauthorized();

        return NoContent();
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();

        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await users.GetUserAsync(User);

        if (user is null)
            return Unauthorized();

        return Ok(new { user.Id, user.Name, user.Email, user.AvatarUrl });
    }
}