namespace ECommerceAPI.Application.DTOs.Auth;

public record RegisterRequest(string Email, string Password);
public record LoginRequest(string Email, string Password);
public record TokenResponse(string AccessToken, string RefreshToken, DateTime Expiry);
public record RefreshRequest(string RefreshToken);