using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

/// <summary>
/// Signals main facade class
/// inner+class:A+B;
/// </summary>
public static partial class Signals
{
    private static Dictionary<Type, ISignal> signals = new Dictionary<Type, ISignal>();
    /// <summary>Handler对应的ISignal类型Hash和Tag</summary>
    private static Dictionary<Delegate, (string, string)> handlerDict = new Dictionary<Delegate, (string, string)>();
    private static Func<string, Type> typeResolver;

    /// <summary>对应的Tag所有的Handler</summary>
    private static Dictionary<string,List<Delegate>> tagHandlerDict = new Dictionary<string, List<Delegate>>();
    public static bool IsMainThread => SignalsPlatform.IsMainThread;

    public static void AddTypeResolver(Func<string, Type> resolver)
    {
        typeResolver = resolver;
    }

    public static SType Get<SType>() where SType : ISignal, new()
    {
        Type signalType = typeof(SType);
        return (SType)_internal_Get(signalType);
    }

    public static ISignal Get(Type type)
    {
        if (typeof(ISignal).IsAssignableFrom(type))
        {
            return _internal_Get(type) as ISignal;
        }
        return null;
    }

    /// <summary>
    /// 有潜在的错误,assembly加载问题可能导致Type.GetType无法获得类型信息.
    /// </summary>
    /// <param name="typeName"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public static ISignal Get(string typeName)
    {
        Type signalType = Type.GetType(typeName);
        if (signalType == null && typeResolver != null)
        {
            signalType = typeResolver(typeName);
        }
        if (signalType != null)
        {
            return _internal_Get(signalType) as ISignal;
        }

        if (signalType == null)
        {
            var signal = GetByFullName(typeName);
            if (signal != null)
            {
                return signal;
            }
            throw new Exception($"{typeName} is Not a Valid Type Name");
        }
           
        return _internal_Get(signalType) as ISignal;
    }

    /// <summary>只Get不创建,无法知道创建</summary>
    public static ISignal GetByHash(string hashName)
    {
        foreach (var t in signals.Values)
        {
            if (t.Hash() == hashName)
            {
                return t;
            }
        }
        return null;
    }

    private static ISignal GetByFullName(string typeName)
    {
        foreach (var t in signals)
        {
            if (t.Key.Name == typeName)
            {
                return t.Value;
            }
        }
        return null;
    }

    private static ISignal _internal_Get(Type signalType)
    {
        ISignal signal;
        if (signals.TryGetValue(signalType, out signal))
        {
            return signal as ISignal;
        }
        return Bind(signalType) as ISignal;
    }

    public static void RemoveHandler(System.Delegate handler)
    {
        if (handler == null)
            return;
        if (handlerDict.ContainsKey(handler))
        {
            (var hash, var group) = handlerDict[handler];
            var signal = GetSignalByHash(hash);
            if(signal is IRemoveable removeable){
                removeable.RemoveHandler(handler);
            }

            if (!string.IsNullOrEmpty(group))
            {
                RemoveFromTagList(group, handler);
            }
        }
    }

    private static void RemoveFromTagList(string group, Delegate handler)
    {
        if (tagHandlerDict.TryGetValue(group, out var list))
        {
            list.Remove(handler);
            if (list.Count == 0)
            {
                tagHandlerDict.Remove(group);
            }
        }
    }

    //
    public static void RemoveHandlersByTag(string tag)
    {
        if (tagHandlerDict.TryGetValue(tag, out var list))
        {
            tagHandlerDict.Remove(tag);
            for (int i = 0; i < list.Count; i++)
            {
                RemoveHandler((System.Delegate)list[i]);
            }
        }
        LogError($"RemoveTag:{tag}");
    }

    public static bool HasInstanceOfTag(string tag)
    {
        return tagHandlerDict.ContainsKey(tag);
    }
    private static ISignal Bind(Type signalType)
    {
        ISignal signal;
        if (signals.TryGetValue(signalType, out signal))
        {
            LogError(string.Format("Signal already registered for type {0}", signalType.ToString()));
            return signal;
        }

        signal = (ISignal)Activator.CreateInstance(signalType);
        signals.Add(signalType, signal);
        signal.SetUpdateHandler(_OnAddHandler, _RemoveHandler);
        return signal;
    }

    /// <summary>
    /// 需要一个链表,否则重复添加的情况,无法处理.
    /// </summary>
    /// <param name="signal"></param>
    /// <param name="handler"></param>
    private static void _OnAddHandler(ISignal signal, Delegate handler,string group)
    {
        //UnityEngine.Debug.Assert(!handlerDict.ContainsKey(handler)|| handlerDict[handler] == signal.Hash,"duplicate add");
        var hash = signal.Hash();
#if SIGNAL_DEBUG
        if (handlerDict.TryGetValue(handler,out var oldHash) && oldHash.Item1 != hash)
        {
            throw new Exception("Dupl Add");
        }
#endif
        handlerDict[handler] = (hash, group);
        if (!string.IsNullOrEmpty(group))
        {
            if(tagHandlerDict.TryGetValue(group,out var list))
            {
                list.Add(handler);
            }
            else
            {
                list = new List<Delegate>();
                list.Add(handler);
                tagHandlerDict[group] = list;
            }
        }
    }

    private static void _RemoveHandler(ISignal signal, Delegate handler)
    {
        if(handlerDict.TryGetValue(handler, out var item)) {
            handlerDict.Remove(handler);
            var tag = item.Item2;
            if (!string.IsNullOrEmpty(tag))
            {
                RemoveFromTagList(tag, handler);
            }
        }
    }

    private static ISignal Bind<T>() where T : ISignal, new()
    {
        return Bind(typeof(T));
    }

    private static ISignal GetSignalByHash(string signalHash)
    {
        foreach (ISignal signal in signals.Values)
        {
            if (signal.Hash() == signalHash)
            {
                return signal;
            }
        }
        return null;
    }

    private static void LogError(string content)
    {
        SignalsPlatform.LogError(content);
    }
}
