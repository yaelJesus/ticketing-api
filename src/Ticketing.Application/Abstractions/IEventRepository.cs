using Ticketing.Domain.Entities;

namespace Ticketing.Application.Abstractions
{
    public interface IEventRepository
    {
        Task<Event?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<Event>> GetAllAsync(CancellationToken ct);
        Task AddAsync(Event evt, CancellationToken ct);
    }
}
