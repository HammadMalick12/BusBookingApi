using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Application.Interfaces.Services;

namespace Infrastructure.Services;

public class SmtpEmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IOptions<EmailSettings> emailSettings, ILogger<SmtpEmailService> logger)
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;
    }

    public async Task<bool> SendConfirmationEmailAsync(string toEmail, Guid bookingId, string customerName)
    {
        _logger.LogInformation("Preparing to send confirmation email to: {Email} for booking: {BookingId}",
            toEmail, bookingId);

        try
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            email.To.Add(new MailboxAddress(customerName, toEmail));
            email.Subject = $"Booking Confirmation - #{bookingId.ToString().Substring(0, 8).ToUpper()}";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <!DOCTYPE html>
                    <html>
                    <head>
                        <style>
                            body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
                            .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                            .header {{ background: #4CAF50; color: white; padding: 20px; text-align: center; }}
                            .content {{ padding: 20px; background: #f9f9f9; }}
                            .booking-ref {{ font-size: 24px; font-weight: bold; color: #4CAF50; }}
                            .footer {{ text-align: center; padding: 20px; color: #777; }}
                        </style>
                    </head>
                    <body>
                        <div class='container'>
                            <div class='header'>
                                <h1>Booking Confirmed!</h1>
                            </div>
                            <div class='content'>
                                <p>Dear <strong>{customerName}</strong>,</p>
                                <p>Your booking has been successfully confirmed.</p>
                                <p>Your booking reference number is:</p>
                                <p class='booking-ref'>{bookingId.ToString().Substring(0, 8).ToUpper()}</p>
                                <p>Thank you for choosing our service. We look forward to serving you!</p>
                                <p>Best regards,<br><strong>Bus Booking System Team</strong></p>
                            </div>
                            <div class='footer'>
                                <p>This is an automated message, please do not reply.</p>
                                <p>&copy; 2024 Bus Booking System. All rights reserved.</p>
                            </div>
                        </div>
                    </body>
                    </html>"
            };

            email.Body = bodyBuilder.ToMessageBody();

            using var smtp = new SmtpClient();
            _logger.LogDebug("Connecting to SMTP server: {Host}:{Port}", _emailSettings.Host, _emailSettings.Port);

            await smtp.ConnectAsync(
                _emailSettings.Host,
                _emailSettings.Port,
                _emailSettings.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);

            if (!string.IsNullOrEmpty(_emailSettings.Username))
            {
                _logger.LogDebug("Authenticating with SMTP server");
                await smtp.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
            }

            _logger.LogDebug("Sending email message");
            await smtp.SendAsync(email);

            _logger.LogDebug("Disconnecting from SMTP server");
            await smtp.DisconnectAsync(true);

            _logger.LogInformation("Email sent successfully to: {Email} for booking: {BookingId}",
                toEmail, bookingId);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to: {Email} for booking: {BookingId}. Error: {ErrorMessage}",
                toEmail, bookingId, ex.Message);
            return false;
        }
    }
}
