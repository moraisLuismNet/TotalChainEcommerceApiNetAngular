using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Infrastructure.Services;

public class OpenWAWhatsAppProvider : IWhatsAppProvider
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OpenWAWhatsAppProvider> _logger;
    private readonly IOpenWASessionService _sessionService;

    public string Name => "OpenWA";

    public OpenWAWhatsAppProvider(HttpClient httpClient, IConfiguration configuration, ILogger<OpenWAWhatsAppProvider> logger, IOpenWASessionService sessionService)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _sessionService = sessionService;
    }

    public async Task SendTextAsync(string to, string message)
    {
        var baseUrl = _configuration["OpenWA:BaseUrl"] ?? "http://localhost:2785/api";
        var apiKey = _configuration["OpenWA:ApiKey"] ?? string.Empty;
        var sessionName = _configuration["OpenWA:SessionId"] ?? "delivery-session";

        var activeSessionId = await _sessionService.EnsureSessionActiveAsync(sessionName);
        if (string.IsNullOrEmpty(activeSessionId))
        {
            _logger.LogError("Failed to ensure OpenWA session '{SessionName}' is active", sessionName);
            throw new InvalidOperationException($"Session '{sessionName}' is not active.");
        }

        var chatId = FormatChatId(to);
        var payload = new { chatId, text = message };
        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Remove("X-API-Key");
        if (!string.IsNullOrEmpty(apiKey))
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);

        var response = await _httpClient.PostAsync($"{baseUrl}/sessions/{activeSessionId}/messages/send-text", content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("OpenWA send failed: {Error}", error);
            throw new InvalidOperationException($"WhatsApp send failed: {error}");
        }

        _logger.LogInformation("WhatsApp message sent to {To}", to);
    }

    private static string FormatChatId(string phoneNumber)
    {
        var clean = phoneNumber.Replace("+", "").Replace("-", "").Replace(" ", "");
        return $"{clean}@c.us";
    }
}
