using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Domain.Models;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Email;

public class EmailService : IEmailService
{
    private readonly TotalChainEcommerceApiNetContext _context;
    private readonly EmailConfiguration _emailConfig;
    private readonly HttpClient _httpClient;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailService> _logger;

    public EmailService(TotalChainEcommerceApiNetContext context, IOptions<EmailConfiguration> emailOptions, HttpClient httpClient, IServiceScopeFactory scopeFactory, ILogger<EmailService> logger)
    {
        _context = context;
        _emailConfig = emailOptions.Value;
        _httpClient = httpClient;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body, string emailType, int? orderId = null)
    {
        var emailQueue = new EmailQueue
        {
            ToEmail = toEmail, Subject = subject, Body = body, EmailType = emailType,
            ScheduledSendTime = DateTime.UtcNow, OrderId = orderId, CreatedAt = DateTime.UtcNow, ErrorMessage = string.Empty
        };
        _context.EmailQueues.Add(emailQueue);
        await _context.SaveChangesAsync();
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var scopedContext = scope.ServiceProvider.GetRequiredService<TotalChainEcommerceApiNetContext>();
                await ProcessEmailQueueInternal(scopedContext);
            }
            catch (Exception ex) { _logger.LogError(ex, "Background email processing failed"); }
        });
    }

    private async Task ProcessEmailQueueInternal(TotalChainEcommerceApiNetContext context)
    {
        var pendingEmails = context.EmailQueues.Where(e => e.SentAt == null).OrderBy(e => e.CreatedAt).ToList();
        if (!pendingEmails.Any()) return;
        foreach (var email in pendingEmails)
        {
            try { await SendEmailInternal(email); email.SentAt = DateTime.UtcNow; email.ErrorMessage = string.Empty; }
            catch (Exception ex) { email.ErrorMessage = $"Failed at {DateTime.UtcNow}: {ex.Message}"; _logger.LogError(ex, "Error sending queued email {EmailQueueId}", email.EmailQueueId); }
        }
        await context.SaveChangesAsync();
    }

    private async Task SendEmailInternal(EmailQueue email)
    {
        var request = new { sender = new { email = _emailConfig.FromEmail, name = _emailConfig.FromName }, to = new[] { new { email = email.ToEmail } }, subject = email.Subject, htmlContent = email.Body };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("api-key", _emailConfig.BrevoApiKey);
        _httpClient.DefaultRequestHeaders.Add("accept", "application/json");
        var response = await _httpClient.PostAsync("https://api.brevo.com/v3/smtp/email", content);
        if (!response.IsSuccessStatusCode) throw new Exception($"Failed to send email: {response.StatusCode}");
    }
}
