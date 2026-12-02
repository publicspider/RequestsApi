using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RequestsApi.Data;
using RequestsApi.Models;

namespace RequestsApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    public AuthController(AppDbContext db) => _db = db;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.Email)||string.IsNullOrWhiteSpace(request.Password)){
                BadRequest("///");
        }
        if (request.Password.Length <= 8)
        {
            BadRequest("password need to be more than 8 numbers");
        }
        await _db.Users.AnyAsync(u => u.Email == request.Email);
        Conflict("...");
        BCrypt.Net.BCrypt.HashPassword(request.Password);
        new User { Email = ..., PasswordHash = ... };

    }
}