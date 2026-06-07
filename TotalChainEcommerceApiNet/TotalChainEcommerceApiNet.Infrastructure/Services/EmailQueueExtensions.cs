using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Infrastructure.Services;

public static class EmailQueueExtensions
{
    public static MailMessageDTO ToMailDTO(this EmailQueueDTO e) => new()
    {
        Id = e.EmailQueueId,
        ToEmail = e.ToEmail,
        Subject = e.Subject,
        Body = e.Body,
        EmailType = e.EmailType,
        ScheduledSendTime = e.ScheduledSendTime,
        SentAt = e.SentAt,
        ErrorMessage = e.ErrorMessage,
        CreatedAt = e.CreatedAt,
        OrderId = e.OrderId,
        Metadata = e.Metadata
    };

    public static IEnumerable<MailMessageDTO> ToMailDTO(this IEnumerable<EmailQueueDTO> emails) =>
        emails.Select(ToMailDTO);
}
