// src/Application/Services/IAuthService.cs
namespace ECommerceAPI.Application.Services;

using ECommerceAPI.Application.DTOs.Auth;

public interface IAuthService
{
    Task<TokenResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<TokenResponse> RefreshAsync(RefreshRequest request, CancellationToken ct = default);
}