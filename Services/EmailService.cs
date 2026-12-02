using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;

namespace oocak_aspnet.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendOtpEmailAsync(string toEmail, string username, string otp)
    {
        var email = new MimeMessage();
        
        // 1. Set Sender and Receiver
        email.From.Add(MailboxAddress.Parse(_config["Email:User"]!));
        email.To.Add(MailboxAddress.Parse(toEmail));
        email.Subject = "Your one-time code for Password Reset";

        // 2. Set the HTML Body (matching your Node.js template)
        email.Body = new TextPart(TextFormat.Html) 
        { 
            Text = $"<p>Hello {username},</p><br><br><p>Your OTP is: <strong>{otp}</strong>. It is valid for 5 minutes.</p>"
        };

        // 3. Connect and Send
        using var smtp = new SmtpClient();

        // Disable the certificate revocation check that is failing on macOS
        smtp.CheckCertificateRevocation = false;
        
        // Gmail SMTP Server settings
        await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_config["Email:User"]!, _config["Email:Pass"]!);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }
}