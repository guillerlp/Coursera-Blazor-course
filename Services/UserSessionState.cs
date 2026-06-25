public class UserSessionState
{
    public User? CurrentUser { get; private set; }

    private readonly HashSet<Guid> _registeredEventIds = new();
    public IReadOnlyCollection<Guid> RegisteredEventIds => _registeredEventIds;

    public event Action? OnChange;

    public bool IsSignedIn => CurrentUser is not null;

    public void SignIn(User user)
    {
        CurrentUser = user;
        NotifyStateChanged();
    }

    public void AddRegistration(Guid eventId)
    {
        _registeredEventIds.Add(eventId);   
        NotifyStateChanged();
    }

    public bool IsRegisteredFor(Guid eventId) => _registeredEventIds.Contains(eventId);

    public void SignOut()
    {
        CurrentUser = null;
        _registeredEventIds.Clear();
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}