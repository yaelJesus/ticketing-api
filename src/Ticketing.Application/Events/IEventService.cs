namespace Ticketing.Application.Events
{
    public interface IEventService
    {
        Task<EventResponse> CreateAsync(CreateEventRequest request, CancellationToken ct);
        Task<EventResponse> UpdateAsync(Guid id, UpdateEventRequest request, CancellationToken ct);
        Task<EventResponse> GetAsync(Guid id, CancellationToken ct);
        Task<List<EventResponse>> GetAllAsync(CancellationToken ct);
        Task DeleteAsync(Guid id, CancellationToken ct);
    }
}
