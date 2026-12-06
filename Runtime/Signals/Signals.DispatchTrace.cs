using System;
using System.Collections.Generic;
using System.Text;

public static class SignalsDispatchTrace
{
    private sealed class TraceInfo
    {
        public string SignalHash { get; set; }
        public string SignalType { get; set; }
        public string EventId { get; set; }
        public long StartTime { get; set; }
        public int Depth { get; set; }
    }

    private static readonly Stack<TraceInfo> TraceStack = new Stack<TraceInfo>();
    private static readonly object Sync = new object();

    public static double TimeThresholdMs { get; set; } = 2.0;
    public static int DepthThreshold { get; set; } = 5;
    public static bool Enabled { get; set; } = true;

    public static void BeginDispatch(ISignal signal, string eventId = null)
    {
        if (!Enabled)
        {
            return;
        }

        lock (Sync)
        {
            int currentDepth = TraceStack.Count;
            TraceStack.Push(new TraceInfo
            {
                SignalHash = signal.Hash(),
                SignalType = signal.GetType().Name,
                EventId = eventId,
                StartTime = SignalsPlatform.GetCurrentTimeMs(),
                Depth = currentDepth
            });

            if (currentDepth + 1 > DepthThreshold)
            {
                SignalsPlatform.LogWarning($"[SignalTrace] Signal dispatch depth exceeds threshold ({DepthThreshold}): {GetTracePath()}");
            }
        }
    }

    public static void EndDispatch(ISignal signal, string eventId = null)
    {
        if (!Enabled)
        {
            return;
        }

        lock (Sync)
        {
            if (TraceStack.Count == 0)
            {
                SignalsPlatform.LogError("[SignalTrace] Signal dispatch trace stack is empty, EndDispatch called without BeginDispatch");
                return;
            }

            var traceInfo = TraceStack.Pop();
            double duration = SignalsPlatform.GetCurrentTimeMs() - traceInfo.StartTime;

            if (traceInfo.SignalHash != signal.Hash())
            {
                SignalsPlatform.LogError($"[SignalTrace] Signal dispatch trace mismatch: expected {traceInfo.SignalHash}, got {signal.Hash()}");
            }

            if (duration >= TimeThresholdMs)
            {
                string eventInfo = string.IsNullOrEmpty(traceInfo.EventId)
                    ? traceInfo.SignalType
                    : $"{traceInfo.SignalType}[{traceInfo.EventId}]";
                string tracePath = GetTracePathWithCurrent(traceInfo);
                SignalsPlatform.LogWarning($"[SignalTrace] Signal dispatch took {duration:F2}ms (threshold: {TimeThresholdMs}ms): {eventInfo} at depth {traceInfo.Depth}\nTrace: {tracePath}");
            }
        }
    }

    public static void Clear()
    {
        lock (Sync)
        {
            TraceStack.Clear();
        }
    }

    public static int GetCurrentDepth()
    {
        lock (Sync)
        {
            return TraceStack.Count;
        }
    }

    private static string GetTracePath()
    {
        if (TraceStack.Count == 0)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        var stackArray = TraceStack.ToArray();
        Array.Reverse(stackArray);

        for (int i = 0; i < stackArray.Length; i++)
        {
            AppendTraceSegment(builder, stackArray[i], i > 0);
        }

        return builder.ToString();
    }

    private static string GetTracePathWithCurrent(TraceInfo current)
    {
        var builder = new StringBuilder();
        var stackArray = TraceStack.ToArray();
        Array.Reverse(stackArray);

        for (int i = 0; i < stackArray.Length; i++)
        {
            AppendTraceSegment(builder, stackArray[i], i > 0);
        }

        AppendTraceSegment(builder, current, stackArray.Length > 0);
        return builder.ToString();
    }

    private static void AppendTraceSegment(StringBuilder builder, TraceInfo info, bool needsSeparator)
    {
        if (needsSeparator)
        {
            builder.Append(" -> ");
        }

        if (string.IsNullOrEmpty(info.EventId))
        {
            builder.Append(info.SignalType);
        }
        else
        {
            builder.Append($"{info.SignalType}[{info.EventId}]");
        }

        builder.Append($"({info.Depth})");
    }
}
