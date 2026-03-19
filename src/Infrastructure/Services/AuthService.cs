namespace ECommerceAPI.Infrastructure.Services;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;
using ECommerceAPI.Application.DTOs.Auth;
using ECommerceAPI.Application.Services;
using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

public class AuthService(IUnitOfWork uow, IConfiguration config) : IAuthService
{
    public async Task<TokenResponse> RegisterAsync(RegisterRequest req, CancellationToken ct = default)
    {
        // Email unique kontrolü
        var existing = (await uow.Users.GetAllAsync(ct))
            .FirstOrDefault(u => u.Email == req.Email);
        if (existing is not null)
            throw new InvalidOperationException("Bu email zaten kayıtlı.");

        var user = new User
        {
            Email        = req.Email.ToLowerInvariant(),
            PasswordHash = BCrypt.HashPassword(req.Password)
        };

        await uow.Users.AddAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return GenerateTokens(user);
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest req, CancellationToken ct = default)
    {
        var user = (await uow.Users.GetAllAsync(ct))
            .FirstOrDefault(u => u.Email == req.Email.ToLowerInvariant())
            ?? throw new UnauthorizedAccessException("Geçersiz email veya şifre.");

        if (!BCrypt.Verify(req.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Geçersiz email veya şifre.");

        var tokens = GenerateTokens(user);

        // Refresh token'ı DB'ye kaydet
        user.RefreshToken       = tokens.RefreshToken;
        user.RefreshTokenExpiry = tokens.Expiry.AddDays(7);
        uow.Users.Update(user);
        await uow.SaveChangesAsync(ct);

        return tokens;
    }

    public async Task<TokenResponse> RefreshAsync(RefreshRequest req, CancellationToken ct = default)
    {
        var user = (await uow.Users.GetAllAsync(ct))
            .FirstOrDefault(u => u.RefreshToken == req.RefreshToken
                              && u.RefreshTokenExpiry > DateTime.UtcNow)
            ?? throw new UnauthorizedAccessException("Geçersiz veya süresi dolmuş refresh token.");

        var tokens = GenerateTokens(user);
        user.RefreshToken       = tokens.RefreshToken;
        user.RefreshTokenExpiry = tokens.Expiry.AddDays(7);
        uow.Users.Update(user);
        await uow.SaveChangesAsync(ct);

        return tokens;
    }

    // ── Private helpers ──────────────────────────────────────────────────

    private TokenResponse GenerateTokens(User user)
    {
        var expiry      = DateTime.UtcNow.AddHours(1);
        var accessToken = CreateJwt(user, expiry);
        var refresh     = GenerateRefreshToken();
        return new TokenResponse(accessToken, refresh, expiry);
    }

    private string CreateJwt(User user, DateTime expiry)
    {
        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer:   config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims:   claims,
            expires:  expiry,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
}