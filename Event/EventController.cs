using System;

namespace Blaster.Event
{
    public class EventController<T>
    {
        public event Action<T> baseEvent;
        public void InvokeEvent(T type) => baseEvent?.Invoke(type);
        public void AddListener(Action<T> add_Listener) => baseEvent += add_Listener;
        public void RemoveListener(Action<T> rm_Listener) => baseEvent -= rm_Listener;
    }
}

