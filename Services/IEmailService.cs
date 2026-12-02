namespace oocak_aspnet.Services;

public interface IEmailService
{
    Task SendOtpEmailAsync(string toEmail, string username, string otp);
}