using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IOpenWASessionService
{
    Task<OpenWASessionResult> CreateSessionAsync(string name);
    Task<string?> EnsureSessionActiveAsync(string sessionName);
    Task<SessionStatus?> GetSessionStatusAsync(string sessionName);
    Task<byte[]?> GetQrImageAsync(string sessionId);
}
