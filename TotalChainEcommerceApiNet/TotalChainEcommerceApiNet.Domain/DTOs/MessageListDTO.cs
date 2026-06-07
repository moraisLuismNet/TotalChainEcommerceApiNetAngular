namespace TotalChainEcommerceApiNet.Domain.DTOs;

public class MessageListDTO
{
    public IEnumerable<WhatsAppMessageDTO> WhatsAppMessages { get; set; } = [];
}
