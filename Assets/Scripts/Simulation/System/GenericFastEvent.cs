using System;
using System.Collections.Generic;
using UnityEngine;

public class GenericFastEvent<T>
{
    private readonly List<Action<T>> _listeners = new List<Action<T>>();

    public void Subscribe(Action<T> listener)
    {
        if (!_listeners.Contains(listener))
        {
            _listeners.Add(listener);
        }
    }

    public void Unsubscribe(Action<T> listener)
    {
        _listeners.Remove(listener);
    }

    public void Invoke(T payload)
    {
        for (int i = _listeners.Count - 1; i >= 0; i--)
        {
            _listeners[i]?.Invoke(payload);
        }
    }

    public void Clear()
    {
        _listeners.Clear();
    }
}
