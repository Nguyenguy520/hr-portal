namespace HRPortal.Application.Common.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendPasswordResetEmailAsync(string to, string resetLink);
    Task SendEmailVerificationAsync(string to, string verificationLink);
    Task SendWelcomeEmailAsync(string to, string firstName);
}
