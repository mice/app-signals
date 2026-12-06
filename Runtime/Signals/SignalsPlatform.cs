using System.Diagnostics;
using System.Threading;

internal static class SignalsPlatform
{
    private static int _mainThreadId = Thread.CurrentThread.ManagedThreadId;

    public static bool IsMainThread => Thread.CurrentThread.ManagedThreadId == _mainThreadId;

    public static void ResetMainThread()
    {
        _mainThreadId = Thread.CurrentThread.ManagedThreadId;
    }

    public static long GetCurrentTimeMs()
    {
#if UNITY_5_3_OR_NEWER
        return (long)(UnityEngine.Time.realtimeSinceStartup * 1000);
#else
        return (long)(Stopwatch.GetTimestamp() * 1000.0 / Stopwatch.Frequency);
#endif
    }

    public static void BeginDispatchSample()
    {
#if UNITY_EDITOR
        UnityEngine.Profiling.Profiler.BeginSample("Signals Dispatch");
#endif
    }

    public static void EndDispatchSample()
    {
#if UNITY_EDITOR
        UnityEngine.Profiling.Profiler.EndSample();
#endif
    }

    public static void LogError(string message)
    {
#if UNITY_5_3_OR_NEWER
        UnityEngine.Debug.LogError(message);
#else
        Trace.TraceError(message);
#endif
    }

    public static void LogWarning(string message)
    {
#if UNITY_5_3_OR_NEWER
        UnityEngine.Debug.LogWarning(message);
#else
        Trace.TraceWarning(message);
#endif
    }

#if UNITY_5_3_OR_NEWER
    [UnityEngine.RuntimeInitializeOnLoadMethod]
    private static void InitializeOnLoad()
    {
        ResetMainThread();
    }
#endif
}
