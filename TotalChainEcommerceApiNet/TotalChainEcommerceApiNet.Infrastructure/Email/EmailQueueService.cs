using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Email;

public class EmailQueueService : IEmailQueueService
{
    private readonly IEmailQueueRepository _repository;
    public EmailQueueService(IEmailQueueRepository repository) => _repository = repository;

    public async Task<IEnumerable<EmailQueueDTO>> GetAllEmailQueues()
    {
        var queues = await _repository.GetAll();
        return queues.Select(q => new EmailQueueDTO
        {
            EmailQueueId = q.EmailQueueId, ToEmail = q.ToEmail, Subject = q.Subject, Body = q.Body,
            EmailType = q.EmailType, ScheduledSendTime = q.ScheduledSendTime, SentAt = q.SentAt,
            ErrorMessage = q.ErrorMessage, CreatedAt = q.CreatedAt, OrderId = q.OrderId, Metadata = q.Metadata
        });
    }

    public async Task<IEnumerable<EmailQueueDTO>> GetByRecipientEmailAsync(string email)
    {
        var queues = await _repository.GetByRecipientEmailAsync(email);
        return queues.Select(q => new EmailQueueDTO
        {
            EmailQueueId = q.EmailQueueId, ToEmail = q.ToEmail, Subject = q.Subject, Body = q.Body,
            EmailType = q.EmailType, ScheduledSendTime = q.ScheduledSendTime, SentAt = q.SentAt,
            ErrorMessage = q.ErrorMessage, CreatedAt = q.CreatedAt, OrderId = q.OrderId, Metadata = q.Metadata
        });
    }

    public async Task<EmailQueueDTO?> GetEmailQueue(int id)
    {
        var q = await _repository.GetById(id);
        if (q == null) return null;
        return new EmailQueueDTO
        {
            EmailQueueId = q.EmailQueueId, ToEmail = q.ToEmail, Subject = q.Subject, Body = q.Body,
            EmailType = q.EmailType, ScheduledSendTime = q.ScheduledSendTime, SentAt = q.SentAt,
            ErrorMessage = q.ErrorMessage, CreatedAt = q.CreatedAt, OrderId = q.OrderId, Metadata = q.Metadata
        };
    }

    public async Task UpdateEmailQueue(int id, UpdateEmailQueueDTO dto)
    {
        var q = await _repository.GetById(id);
        if (q == null) return;
        q.ToEmail = dto.ToEmail; q.Subject = dto.Subject; q.Body = dto.Body; q.EmailType = dto.EmailType;
        q.ScheduledSendTime = dto.ScheduledSendTime; q.SentAt = dto.SentAt; q.ErrorMessage = dto.ErrorMessage ?? string.Empty;
        q.OrderId = dto.OrderId; q.Metadata = dto.Metadata;
        _repository.Update(q);
        await _repository.Save();
    }

    public async Task<EmailQueueDTO> CreateEmailQueue(CreateEmailQueueDTO dto)
    {
        var q = new EmailQueue
        {
            ToEmail = dto.ToEmail, Subject = dto.Subject, Body = dto.Body, EmailType = dto.EmailType,
            ScheduledSendTime = dto.ScheduledSendTime, SentAt = dto.SentAt, ErrorMessage = dto.ErrorMessage ?? string.Empty,
            CreatedAt = DateTime.UtcNow, OrderId = dto.OrderId, Metadata = dto.Metadata
        };
        await _repository.Add(q);
        await _repository.Save();
        return new EmailQueueDTO
        {
            EmailQueueId = q.EmailQueueId, ToEmail = q.ToEmail, Subject = q.Subject, Body = q.Body,
            EmailType = q.EmailType, ScheduledSendTime = q.ScheduledSendTime, SentAt = q.SentAt,
            ErrorMessage = q.ErrorMessage, CreatedAt = q.CreatedAt, OrderId = q.OrderId, Metadata = q.Metadata
        };
    }

    public async Task DeleteEmailQueue(int id)
    {
        var q = await _repository.GetById(id);
        if (q != null) { _repository.Delete(q); await _repository.Save(); }
    }
}
