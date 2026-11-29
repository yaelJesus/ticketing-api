namespace Ticketing.Application.Events
{
    public record CreateEventRequest(string Name, DateTime StartAt);
    public record UpdateEventRequest(string Name, DateTime StartAt);
    public record EventResponse(Guid Id, string Name, DateTime StartAt, string Status);
}
