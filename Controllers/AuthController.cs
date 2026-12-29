using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RequestsApi.Data;
using RequestsApi.Models;

namespace RequestsApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;//חיבור למסד
    private readonly IConfiguration _config;//גישה לקובץ הגדרות

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Email and password are required.");
        }
        if (request.Password.Length <= 8)
        {
            return BadRequest("password need to be more than 8 numbers");
        }
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();//מתקן רווחים אותיות גדולות קטנות וכדומה
        var exists = await _db.Users.AnyAsync(u => u.Email == normalizedEmail);
        if (exists)
            return Conflict("A user with this email already exists.");
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            Email = normalizedEmail,
            PasswordHash = passwordHash
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        // 7. מחזיר 201 Created עם המזהה והאימייל של המשתמש החדש
        return Created("", new { user.Id, user.Email });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Email and password are required.");
        }
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials."); // מחזיר 401 אם הפרטים שגויים

        //שליפת המפתח הסודי של ה-JWT מההגדרות (appsettings.json)
        var jwtKey = _config["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
            return StatusCode(500, "JWT signing key is not configured.");
        // 5. הגדרת ה-Claims (הפרטים שיישמרו בתוך ה-JWT Token)
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // מזהה המשתמש
            new Claim(ClaimTypes.Email, user.Email), // אימייל המשתמש
            new Claim(ClaimTypes.Role, user.Role)        //תפקיד       
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));//יצירת מפתח תתימה
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),//תוקן תקף לשעתיים
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new { token = tokenString });


    }

}