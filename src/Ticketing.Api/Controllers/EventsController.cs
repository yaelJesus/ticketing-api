using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Events;

namespace Ticketing.Api.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _service;
        public EventsController(IEventService service) => _service = service;

        [HttpPost]
        public async Task<ActionResult<EventResponse>> Create(CreateEventRequest request, CancellationToken ct)
        {
            var created = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<EventResponse>> GetById(Guid id, CancellationToken ct) => Ok(await _service.GetAsync(id, ct));

        [HttpGet]
        public async Task<ActionResult<List<EventResponse>>> GetAll(CancellationToken ct) => Ok(await _service.GetAllAsync(ct));

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<EventResponse>> Update(Guid id, UpdateEventRequest request, CancellationToken ct)
            => Ok(await _service.UpdateAsync(id, request, ct));

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
