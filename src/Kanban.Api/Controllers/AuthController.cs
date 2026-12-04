using Kanban.Api.Auth;
using Kanban.Api.Dtos;
using Kanban.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppUser = Kanban.Domain.Entities.User;

namespace Kanban.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly KanbanDbContext _db;
    private readonly TokenService _tokens;
    private readonly PasswordHasher<AppUser> _hasher = new();

    public AuthController(KanbanDbContext db, TokenService tokens)
    {
        _db = db;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (!email.Contains('@'))
            return BadRequest("Email non valida.");
        if (dto.Password.Length < 8)
            return BadRequest("La password deve avere almeno 8 caratteri.");
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict("Esiste già un utente con questa email.");

        var user = new AppUser { Email = email };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return new AuthResponseDto(_tokens.CreateToken(user), user.Email);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        // Stesso messaggio per email sbagliata e password sbagliata: non si rivela quale dei due è errato.
        if (user is null)
            return Unauthorized("Credenziali non valide.");

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result == PasswordVerificationResult.Failed)
            return Unauthorized("Credenziali non valide.");

        return new AuthResponseDto(_tokens.CreateToken(user), user.Email);
    }
}
