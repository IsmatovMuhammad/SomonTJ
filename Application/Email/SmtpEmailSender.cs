using MailKit.Net.Smtp;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MailKit.Security;
using MailKit;

namespace Application.Email;

public class SmtpEmailSender(IConfiguration _configuration) : IEmailSender
{
    private readonly IConfiguration configuration = _configuration;
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(configuration["Smtp:From"]));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("html"){ Text = body};

        using var client = new SmtpClient();

        await client.ConnectAsync(configuration["Smtp:Host"], int.Parse(configuration["Smtp:Port"]),
        SecureSocketOptions.StartTls);

        await client.AuthenticateAsync(configuration["Smtp:Username"], configuration["Smtp:Password"]);

        await client.SendAsync(message);

        await client.DisconnectAsync(true);
    }

}
