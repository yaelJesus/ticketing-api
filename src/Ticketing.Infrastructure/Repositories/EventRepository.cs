using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Domain.Entities;
using Ticketing.Infrastructure.Persistence;

namespace Ticketing.Infrastructure.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly AppDbContext _context;
        public EventRepository(AppDbContext context) => _context = context;

        public Task<Event?> GetByIdAsync(Guid id, CancellationToken ct) => _context.Events.FirstOrDefaultAsync(e => e.Id == id, ct);
        public async Task<List<Event>> GetAllAsync(CancellationToken ct) => await _context.Events.AsNoTracking().OrderBy(e => e.StartAt).ToListAsync(ct);
        public async Task AddAsync(Event evt, CancellationToken ct) => await _context.Events.AddAsync(evt, ct);
    }
}
