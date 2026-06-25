public class EventService
{
    private readonly List<Event> events = new()
    {
        new Event
        {
            Id = Guid.NewGuid(),
            Name = "Event example",
            Location = "Dublin",
            Date = new DateOnly(2026, 7, 10)
        }
    };

    public IEnumerable<Event> GetEvents()
    {
        return events;
    }

    public void AddEvent(Event ev)
    {
        events.Add(ev);
    }

    public void RemoveEvent(Event ev)
    {
        events.Remove(ev);
    }

    public Event? GetEventById(Guid id)
    {
        return events.FirstOrDefault(e=> e.Id == id);
    }

    public bool RegisterUser(Guid eventId, User user)
    {
        var ev = GetEventById(eventId);
        if (ev is null)
            return false;

        user.Id = Guid.NewGuid();
        ev.Users.Add(user);
        return true;
    }

    public void SetAttendance(Guid eventId, Guid userId, bool attended)
    {
        var user = GetEventById(eventId)?
                    .Users.FirstOrDefault(u => u.Id == userId);
        
        if(user is not null)
        {
            user.Attended = attended;
        }
    }
}