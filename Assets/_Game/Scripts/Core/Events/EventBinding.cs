using System;

namespace Core.Events
{
    public class EventBinding<T> : IDisposable
        where T : struct, IGameEvent
    {
        private Action<T> callback;

        public EventBinding(Action<T> callback)
        {
            this.callback = callback;

            EventBus.Subscribe(callback);
        }

        public void Dispose()
        {
            EventBus.Unsubscribe(callback);
        }
    }
}