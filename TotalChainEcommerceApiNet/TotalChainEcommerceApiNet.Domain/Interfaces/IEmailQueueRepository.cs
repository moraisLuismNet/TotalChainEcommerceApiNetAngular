using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IEmailQueueRepository
{
    Task<IEnumerable<EmailQueue>> GetAll();
    Task<IEnumerable<EmailQueue>> GetByRecipientEmailAsync(string email);
    Task<EmailQueue?> GetById(int id);
    Task Add(EmailQueue entity);
    void Update(EmailQueue entity);
    void Delete(EmailQueue entity);
    Task Save();
}
