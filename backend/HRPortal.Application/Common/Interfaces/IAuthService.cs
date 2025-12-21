using HRPortal.Application.Common.Models;
using HRPortal.Application.DTOs.Auth;

namespace HRPortal.Application.Common.Interfaces;

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, string ipAddress);
    Task<Result<LoginResponse>> RefreshTokenAsync(string token, string ipAddress);
    Task<Result> RevokeTokenAsync(string token, string ipAddress);
    Task<Result> RegisterAsync(RegisterRequest request);
    Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request);
    Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<Result> ResetPasswordAsync(ResetPasswordRequest request);
    Task<Result> VerifyEmailAsync(string userId, string token);
    Task<Result> Enable2FAAsync(string userId);
    Task<Result> Verify2FAAsync(string userId, string code);
}
