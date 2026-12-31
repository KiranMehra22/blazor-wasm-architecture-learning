namespace BlazorArchitectureApp.Client.Common;

public abstract class StateContainer : IDisposable
{
    private readonly EventBus _eventBus;
    private readonly List<IDisposable> _subscriptions = new();

    protected StateContainer(EventBus eventBus) => _eventBus = eventBus;

    public event Action? OnChange;

    protected void NotifyStateChanged() => OnChange?.Invoke();

    protected void RegisterListener<T>(Action<T> handler) where T : Event =>
        _subscriptions.Add(_eventBus.Subscribe(handler));

    protected void TriggerEvent(Event e) => _eventBus.Publish(e);

    public void Dispose()
    {
        foreach (var subscription in _subscriptions) subscription.Dispose();
        _subscriptions.Clear();
    }
}
