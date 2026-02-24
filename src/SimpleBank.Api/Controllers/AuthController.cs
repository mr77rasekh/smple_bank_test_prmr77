using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleBank.Api.Models;
using SimpleBank.Api.Services;
using SimpleBank.Infrastructure.Persistence;

namespace SimpleBank.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext db, JwtService jwt) => (_db, _jwt) = (db, jwt);

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.Password == request.Password, ct);

        if (user == null)
            return Unauthorized();

        var token = _jwt.GenerateToken(user.Id, user.Username);
        return Ok(new LoginResponse(token));
    }
}
