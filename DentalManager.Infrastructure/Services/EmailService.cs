using DentalManager.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace DentalManager.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public async Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        // TODO: Implement actual email sending (SendGrid, MailKit, etc.)
        _logger.LogInformation("Email sent to {To} with subject: {Subject}", to, subject);
        
        // For now, just log - replace with actual implementation
        await Task.CompletedTask;
    }
}