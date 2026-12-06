
using System.Collections.Generic;
using System;

public abstract class AbstractDataSignal<T> : ABaseSignal, IRemoveable where T : IEquatable<T>
{
    private Dictionary<T, List<System.Action>> protoHandlerDict = new Dictionary<T, List<System.Action>>();
    private Dictionary<object, T> handlerDict = new Dictionary<object, T>();



    public System.Action AddListener(T proto_id, System.Action handler, string tag = "")
    {
        if (!protoHandlerDict.ContainsKey(proto_id))
        {
            protoHandlerDict[proto_id] = new List<System.Action>(4);
        }

#if SIGNAL_DEBUG
        if (handlerDict.ContainsKey(handler))
        {
            throw new Exception("Dupl Add");
        }
#endif

        if (!protoHandlerDict[proto_id].Contains(handler))
        {
            //UnityEngine.Debug.Assert(!handlerDict.ContainsKey(handler) || (handlerDict[handler].GetHashCode() == proto_id.GetHashCode()), "one handler multi key");
            handlerDict[handler] = proto_id;
            protoHandlerDict[proto_id].Add(handler);
            onAdd(this, handler, tag);
        }
        return handler;
    }


    /// <summary>
    /// Removes a listener from this Signal
    /// </summary>
    /// <param name="handler">Method to be unregistered from signal</param>
    public void RemoveListener(System.Action handler)
    {
        if (handlerDict.ContainsKey(handler))
        {
            var proto_id = handlerDict[handler];
            RemoveListener(proto_id, handler);
        }
    }

    void IRemoveable.RemoveHandler(Delegate handler)
    {
        RemoveListener(handler as System.Action);
    }

    public void RemoveListener(T proto_id, System.Action handler)
    {
        handlerDict.Remove(handler);
        if (protoHandlerDict.ContainsKey(proto_id) && protoHandlerDict[proto_id].Remove(handler))
        {
            onRemove(this, handler);
        }
    }

    /// <summary>
    /// Dispatch this signal
    /// </summary>
    public void Dispatch(T proto_id)
    {
        if (!Signals.IsMainThread)
        {
            throw new InvalidOperationException($"[Signal] Dispatch from non-main thread: {Hash()}");
        }

        string eventId = proto_id?.ToString();
        SignalsDispatchTrace.BeginDispatch(this, eventId);
        SignalsPlatform.BeginDispatchSample();
        try
        {
            if (protoHandlerDict.TryGetValue(proto_id,out var actions))
            {
                for (int i = actions.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        actions[i]?.Invoke();
                    }
                    catch (Exception ex)
                    {
                        SignalsPlatform.LogError($"[Signal] Exception in handler: {actions[i]?.Target}, {actions[i]?.Method}, {ex}");
                    }
                }
            }
        }
        finally
        {
            SignalsPlatform.EndDispatchSample();
            SignalsDispatchTrace.EndDispatch(this, eventId);
        }
    }
}

public abstract class AbstractDataSignal<T, U> : ABaseSignal, IRemoveable
{
    private Dictionary<T, List<System.Action<U>>> protoHandlerDict = new Dictionary<T, List<System.Action<U>>>();
    private Dictionary<object, T> handlerDict = new Dictionary<object, T>();

    public System.Action<U> AddListener(T proto_id, System.Action<U> handler,string tag = "")
    {
        if (!protoHandlerDict.ContainsKey(proto_id))
        {
            protoHandlerDict[proto_id] = new List<System.Action<U>>();
        }

#if SIGNAL_DEBUG
        if (handlerDict.ContainsKey(handler))
        {
            throw new Exception("Dupl Add");
        }
#endif

        if (!protoHandlerDict[proto_id].Contains(handler))
        {
            //UnityEngine.Debug.Assert(!handlerDict.ContainsKey(handler)|| (handlerDict[handler].GetHashCode() == proto_id.GetHashCode()),"one handler multi key");
            handlerDict[handler] = proto_id;
            protoHandlerDict[proto_id].Add(handler);
            onAdd(this, handler, tag);
        }
        return handler;
    }

    /// <summary>
    /// Removes a listener from this Signal
    /// </summary>
    /// <param name="handler">Method to be unregistered from signal</param>
    public void RemoveListener(System.Action<U> handler)
    {
        if (handlerDict.ContainsKey(handler))
        {
            var proto_id = handlerDict[handler];
            RemoveListener(proto_id, handler);
        }
    }

    void IRemoveable.RemoveHandler(Delegate handler)
    {
        RemoveListener(handler as System.Action<U>);
    }

    public void RemoveListener(T proto_id, System.Action<U> handler)
    {
        handlerDict.Remove(handler);
        if (protoHandlerDict.ContainsKey(proto_id) && protoHandlerDict[proto_id].Remove(handler))
        {
            onRemove(this, handler);
        }
    }

    /// <summary>
    /// Dispatch this signal
    /// </summary>
    public void Dispatch(T proto_id, U data)
    {
        if (!Signals.IsMainThread)
        {
            throw new InvalidOperationException($"[Signal] Dispatch from non-main thread: {Hash()}");
        }

        string eventId = proto_id?.ToString();
        SignalsDispatchTrace.BeginDispatch(this, eventId);
        SignalsPlatform.BeginDispatchSample();
        try
        {
            if (protoHandlerDict.TryGetValue(proto_id, out var actions))
            {
                for (int i = actions.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        actions[i]?.Invoke(data);
                    }
                    catch (Exception ex)
                    {
                        SignalsPlatform.LogError($"[Signal] Exception in handler: {actions[i]?.Target}, {actions[i]?.Method}, {ex}");
                    }
                }
            }
        }
        finally
        {
            SignalsPlatform.EndDispatchSample();
            SignalsDispatchTrace.EndDispatch(this, eventId);
        }
    }
}

public abstract class AbstractDataSignal<T, U, V> : ABaseSignal, IRemoveable
{
    private Dictionary<T, List<System.Action<U, V>>> protoHandlerDict = new Dictionary<T, List<System.Action<U, V>>>();
    private Dictionary<object, T> handlerDict = new Dictionary<object, T>();

    public System.Action<U, V> AddListener(T proto_id, System.Action<U, V> handler,string tag = "")
    {
        if (!protoHandlerDict.ContainsKey(proto_id))
        {
            protoHandlerDict[proto_id] = new List<System.Action<U, V>>(4);
        }

#if SIGNAL_DEBUG
        if (handlerDict.ContainsKey(handler))
        {
            throw new Exception("Dupl Add");
        }
#endif

        if (!protoHandlerDict[proto_id].Contains(handler))
        {
            //UnityEngine.Debug.Assert(!handlerDict.ContainsKey(handler) || (handlerDict[handler].GetHashCode() == proto_id.GetHashCode()), "one handler multi key");
            handlerDict[handler] = proto_id;
            protoHandlerDict[proto_id].Add(handler);
            onAdd(this, handler, tag);
        }
        return handler;
    }

    /// <summary>
    /// Removes a listener from this Signal
    /// </summary>
    /// <param name="handler">Method to be unregistered from signal</param>
    public void RemoveListener(System.Action<U, V> handler)
    {
        if (handlerDict.ContainsKey(handler))
        {
            var proto_id = handlerDict[handler];
            RemoveListener(proto_id, handler);
        }
    }

    void IRemoveable.RemoveHandler(Delegate handler)
    {
        RemoveListener(handler as System.Action<U, V>);
    }

    public void RemoveListener(T proto_id, System.Action<U, V> handler)
    {
        handlerDict.Remove(handler);
        if (protoHandlerDict.ContainsKey(proto_id) && protoHandlerDict[proto_id].Remove(handler))
        {
            onRemove(this, handler);
        }
    }

    /// <summary>
    /// Dispatch this signal
    /// </summary>
    public void Dispatch(T proto_id, U data, V param)
    {
        if (!Signals.IsMainThread)
        {
            throw new InvalidOperationException($"[Signal] Dispatch from non-main thread: {Hash()}");
        }

        string eventId = proto_id?.ToString();
        SignalsDispatchTrace.BeginDispatch(this, eventId);
        SignalsPlatform.BeginDispatchSample();
        try
        {
            if (protoHandlerDict.ContainsKey(proto_id))
            {
                for (int i = protoHandlerDict[proto_id].Count - 1; i >= 0; i--)
                {
                    try
                    {
                        protoHandlerDict[proto_id][i]?.Invoke(data, param);
                    }
                    catch (Exception ex)
                    {
                        SignalsPlatform.LogError($"[Signal] Exception in handler: {protoHandlerDict[proto_id][i]?.Target}, {protoHandlerDict[proto_id][i]?.Method}, {ex}");
                    }
                }
            }
        }
        finally
        {
            SignalsPlatform.EndDispatchSample();
            SignalsDispatchTrace.EndDispatch(this, eventId);
        }
    }
}

public abstract class AbstractDataSignal<T, U, V, W> : ABaseSignal, IRemoveable
{
    private Dictionary<T, List<System.Action<U, V, W>>> protoHandlerDict = new Dictionary<T, List<System.Action<U, V, W>>>();
    private Dictionary<object, T> handlerDict = new Dictionary<object, T>();

    public System.Action<U, V, W> AddListener(T proto_id, System.Action<U, V, W> handler, string tag = "")
    {
        if (!protoHandlerDict.ContainsKey(proto_id))
        {
            protoHandlerDict[proto_id] = new List<System.Action<U, V, W>>(4);
        }

#if SIGNAL_DEBUG
        if (handlerDict.ContainsKey(handler))
        {
            throw new Exception("Dupl Add");
        }
#endif

        if (!protoHandlerDict[proto_id].Contains(handler))
        {
            handlerDict[handler] = proto_id;
            protoHandlerDict[proto_id].Add(handler);
            onAdd(this, handler, tag);
        }
        return handler;
    }

    public void RemoveListener(System.Action<U, V, W> handler)
    {
        if (handlerDict.ContainsKey(handler))
        {
            var proto_id = handlerDict[handler];
            RemoveListener(proto_id, handler);
        }
    }

    void IRemoveable.RemoveHandler(Delegate handler)
    {
        RemoveListener(handler as System.Action<U, V, W>);
    }

    public void RemoveListener(T proto_id, System.Action<U, V, W> handler)
    {
        handlerDict.Remove(handler);
        if (protoHandlerDict.ContainsKey(proto_id) && protoHandlerDict[proto_id].Remove(handler))
        {
            onRemove(this, handler);
        }
    }

    public void Dispatch(T proto_id, U data1, V data2, W data3)
    {
        if (!Signals.IsMainThread)
        {
            throw new InvalidOperationException($"[Signal] Dispatch from non-main thread: {Hash()}");
        }

        string eventId = proto_id?.ToString();
        SignalsDispatchTrace.BeginDispatch(this, eventId);
        SignalsPlatform.BeginDispatchSample();
        try
        {
            if (protoHandlerDict.ContainsKey(proto_id))
            {
                for (int i = protoHandlerDict[proto_id].Count - 1; i >= 0; i--)
                {
                    try
                    {
                        protoHandlerDict[proto_id][i]?.Invoke(data1, data2, data3);
                    }
                    catch (Exception ex)
                    {
                        SignalsPlatform.LogError($"[Signal] Exception in handler: {protoHandlerDict[proto_id][i]?.Target}, {protoHandlerDict[proto_id][i]?.Method}, {ex}");
                    }
                }
            }
        }
        finally
        {
            SignalsPlatform.EndDispatchSample();
            SignalsDispatchTrace.EndDispatch(this, eventId);
        }
    }
}

