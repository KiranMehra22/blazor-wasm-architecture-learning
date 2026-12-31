namespace BlazorArchitectureApp.Client.Common;

public abstract class Event { }

public class EventBus
{
    private readonly Dictionary<Type, List<Action<Event>>> _handlers = new();

    public IDisposable Subscribe<T>(Action<T> handler) where T : Event
    {
        if (!_handlers.TryGetValue(typeof(T), out var list))
            _handlers[typeof(T)] = list = new();

        Action<Event> wrapper = e => handler((T)e);
        list.Add(wrapper);
        return new Subscription(() => list.Remove(wrapper));
    }

    public void Publish(Event e)
    {
        if (_handlers.TryGetValue(e.GetType(), out var list))
            foreach (var handler in list.ToArray()) handler(e);
    }

    private sealed class Subscription : IDisposable
    {
        private readonly Action _dispose;
        public Subscription(Action dispose) => _dispose = dispose;
        public void Dispose() => _dispose();
    }
}
