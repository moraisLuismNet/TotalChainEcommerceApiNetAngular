namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IWhatsAppProvider
{
    string Name { get; }
    Task SendTextAsync(string to, string message);
}
