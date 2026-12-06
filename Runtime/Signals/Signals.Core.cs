using System;


/// <summary>
 /// Base interface for Signals
/// Dispatch must be called on the main thread when the runtime enforces thread affinity.
 /// </summary>
public interface ISignal
{
    string Hash();

    void SetUpdateHandler(System.Action<ISignal, Delegate, string> onAdd, System.Action<ISignal, Delegate> onRemove);
}

public interface IRemoveable
{
    void RemoveHandler(Delegate handler);
}

[AttributeUsage(AttributeTargets.Enum|AttributeTargets.Field)]
public class SignalPayloadAttribute : Attribute
{
    public Type[] payloadTypes;

    public SignalPayloadAttribute()
    {
        payloadTypes = Array.Empty<Type>();
    }

    public SignalPayloadAttribute(Type type1)
    {
        payloadTypes = new[] { type1 };
    }

    public SignalPayloadAttribute(Type type1, Type type2)
    {
        payloadTypes = new[] { type1, type2 };
    }

    public SignalPayloadAttribute(Type type1, Type type2, Type type3)
    {
        payloadTypes = new[] { type1, type2, type3 };
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class AsyncSignalAttribute : Attribute
{
}
