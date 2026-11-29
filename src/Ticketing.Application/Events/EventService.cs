using Ticketing.Application.Abstractions;
using Ticketing.Application.Common;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Events
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _events;
        private readonly IUnitOfWork _unitOfWork;

        public EventService(IEventRepository events, IUnitOfWork unitOfWork)
        {
            _events = events;
            _unitOfWork = unitOfWork;
        }

        public async Task<EventResponse> CreateAsync(CreateEventRequest request, CancellationToken ct)
        {
            var evt = new Event(request.Name, request.StartAt);
            await _events.AddAsync(evt, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            return ToResponse(evt);
        }

        public async Task<EventResponse> UpdateAsync(Guid id, UpdateEventRequest request, CancellationToken ct)
        {
            var evt = await GetOrThrowAsync(id, ct);
            evt.UpdateDetails(request.Name, request.StartAt);
            await _unitOfWork.SaveChangesAsync(ct);
            return ToResponse(evt);
        }

        public async Task<EventResponse> GetAsync(Guid id, CancellationToken ct)
            => ToResponse(await GetOrThrowAsync(id, ct));

        public async Task<List<EventResponse>> GetAllAsync(CancellationToken ct)
        {
            var events = await _events.GetAllAsync(ct);
            return events.Select(ToResponse).ToList();
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct)
        {
            var evt = await GetOrThrowAsync(id, ct);
            evt.Deactivate();
            await _unitOfWork.SaveChangesAsync(ct);
        }

        private async Task<Event> GetOrThrowAsync(Guid id, CancellationToken ct) => await _events.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Event {id} was not found.");

        private static EventResponse ToResponse(Event? evt) => new(evt.Id, evt.Name, evt.StartAt, evt.Status.ToString());
    }
}
