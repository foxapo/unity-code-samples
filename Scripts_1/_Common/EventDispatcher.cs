using System;
using System.Collections.Generic;

namespace _Common
{
    /// <summary>
    /// Event dispatcher class for handling events 
    /// </summary>
    public static class EventDispatcher
    {
        public delegate void EventCallback<T>(T data);

        public delegate void EventCallback<T, T1>(T data, T1 arg);

        public delegate void EventCallback<T, T1, T2>(T data, T1 arg, T2 arg1);

        public delegate void EventCallback();

        private static Dictionary<(string, Type), List<Delegate>> _events = new();

        private static Dictionary<string, List<Delegate>> _voidEvents = new();

        public static void RegisterEvent(string eventName, EventCallback listener)
        {
            if (_voidEvents.TryGetValue(eventName, out var listeners))
            {
                if (!listeners.Contains(listener))
                {
                    listeners.Add(listener);
                }
            }
            else
            {
                _voidEvents.Add(eventName, new List<Delegate> { listener });
            }
        }

        public static void RegisterEvent<T>(string eventName, EventCallback<T> listener)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                if (!listeners.Contains(listener))
                {
                    listeners.Add(listener);
                }
            }
            else
            {
                _events.Add((eventName, typeof(T)), new List<Delegate> { listener });
            }
        }

        public static void RegisterEvent<T>(string eventName, EventCallback listener)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                if (!listeners.Contains(listener))
                {
                    listeners.Add(listener);
                }
            }
            else
            {
                _events.Add((eventName, typeof(T)), new List<Delegate> { listener });
            }
        }

        public static void RegisterEvent<T, T1>(string eventName, EventCallback<T, T1> listener)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                if (!listeners.Contains(listener))
                {
                    listeners.Add(listener);
                }
            }
            else
            {
                _events.Add((eventName, typeof(T)), new List<Delegate> { listener });
            }
        }

        public static void RegisterEvent<T, T1>(string eventName, EventCallback<T1> listener)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                if (!listeners.Contains(listener))
                {
                    listeners.Add(listener);
                }
            }
            else
            {
                _events.Add((eventName, typeof(T)), new List<Delegate> { listener });
            }
        }

        public static void RegisterEvent<T, T1, T2>(string eventName, EventCallback<T, T1, T2> listener)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                if (!listeners.Contains(listener))
                {
                    listeners.Add(listener);
                }
            }
            else
            {
                _events.Add((eventName, typeof(T)), new List<Delegate> { listener });
            }
        }

        public static void UnregisterEvent(string eventName, EventCallback listener)
        {
            if (_voidEvents.TryGetValue(eventName, out var listeners))
            {
                listeners.Remove(listener);
            }
        }

        public static void UnregisterEvent<T>(string eventName, EventCallback<T> listener)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                listeners.Remove(listener);
            }
        }

        public static void UnregisterEvent<T, T1>(string eventName, EventCallback<T, T1> listener)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                listeners.Remove(listener);
            }
        }

        public static void UnregisterEvent<T, T1>(string eventName, EventCallback<T1> listener)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                listeners.Remove(listener);
            }
        }

        public static void UnregisterEvent<T, T1, T2>(string eventName, EventCallback<T, T1, T2> listener)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                listeners.Remove(listener);
            }
        }

        public static void DispatchEvent(string eventName)
        {
            if (_voidEvents.TryGetValue(eventName, out var listeners))
            {
                listeners.ForEach(listener => { listener.DynamicInvoke(); });
            }
        }

        public static void DispatchEvent<T>(string eventName, T data)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                listeners.ForEach(listener => { listener.DynamicInvoke(data); });
            }
        }

        public static void DispatchEvent<T, T1>(string eventName, T data, T1 arg)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                listeners.ForEach(listener => { listener.DynamicInvoke(data, arg); });
            }
        }

        public static void DispatchEvent<T, T1>(string eventName, T1 arg)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                listeners.ForEach(listener => { listener.DynamicInvoke(arg); });
            }
        }

        public static void DispatchEvent<T, T1, T2>(string eventName, T data, T1 arg, T2 arg1)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                listeners.ForEach(listener => { listener.DynamicInvoke(data, arg, arg1); });
            }
        }

        public static void DispatchEvent<T>(string eventName)
        {
            if (_events.TryGetValue((eventName, typeof(T)), out var listeners))
            {
                listeners.ForEach(listener => { listener.DynamicInvoke(); });
            }
        }
    }
}