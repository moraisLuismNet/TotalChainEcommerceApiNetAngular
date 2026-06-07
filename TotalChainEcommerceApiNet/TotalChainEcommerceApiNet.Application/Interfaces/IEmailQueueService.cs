using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IEmailQueueService
{
    Task<IEnumerable<EmailQueueDTO>> GetAllEmailQueues();
    Task<IEnumerable<EmailQueueDTO>> GetByRecipientEmailAsync(string email);
    Task<EmailQueueDTO?> GetEmailQueue(int id);
    Task UpdateEmailQueue(int id, UpdateEmailQueueDTO updateEmailQueueDto);
    Task<EmailQueueDTO> CreateEmailQueue(CreateEmailQueueDTO createEmailQueueDto);
    Task DeleteEmailQueue(int id);
}
