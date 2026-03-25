using System;
using System.Collections.Generic;
using UnityEngine;
public class FastEvent
{
    private readonly List<Action> _listeners = new List<Action>();

    public void Subscribe(Action listener)
    {
        if (!_listeners.Contains(listener))
        {
            _listeners.Add(listener);
        }
    }

    public void Unsubscribe(Action listener)
    {
        _listeners.Remove(listener);
    }

    public void Invoke()
    {
        for (int i = _listeners.Count - 1; i >= 0; i--)
        {
            _listeners[i]?.Invoke();
        }
    }

    public void Clear()
    {
        _listeners.Clear();
    }
}