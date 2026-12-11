using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PawMart.Api.Data;
using PawMart.Api.Models;
using PawMart.Api.Security;

namespace PawMart.Api.Controllers;

public sealed record LoginRequest(string Username, string Password);
public sealed record LoginResponse(
    int Id,
    string Username,
    string NamaLengkap,
    string Role,
    string AccessToken,
    DateTimeOffset ExpiresAt);

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(PawMartDbContext db, ApiSessionStore sessions) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await db.Users.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Username == request.Username.Trim(), cancellationToken);
        if (user is null
            || new PasswordHasher<Users>().VerifyHashedPassword(user, user.PasswordHash, request.Password)
                == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Username atau password salah." });

        var session = sessions.Create(user.Id, user.Role);
        return Ok(new LoginResponse(
            user.Id,
            user.Username,
            user.NamaLengkap,
            user.Role,
            session.AccessToken,
            session.ExpiresAt));
    }
}
