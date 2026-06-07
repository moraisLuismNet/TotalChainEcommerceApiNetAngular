namespace TotalChainEcommerceApiNet.Domain.DTOs;

public class MailListDTO
{
    public IEnumerable<MailMessageDTO> MailMessages { get; set; } = [];
}
