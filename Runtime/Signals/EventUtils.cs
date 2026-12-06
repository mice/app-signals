//#define SIGNAL_TYPE_CHECK
using System;

namespace SignalsLib
{
    /// <summary>
    /// 添加register,防止在IL中被使用.而莫名其妙的找不到问题.
    /// enableLateUpdate逻辑:
    /// 当前lateUpdateFrame
    /// Dispatch:frame<=lateUpdateFrame,直接dispatch
    /// Dispatch:frame>lateUpdateFrame,添加记录.lateupdate中处理.
    /// 如果在lateUpdate中多次dispatch,就达不到优化的作用.
    /// </summary>
    public static class SignalsEventUtils
    {
#if SIGNAL_TYPE_CHECK
        private static System.Collections.Generic.HashSet<Type> sign1Dict = new System.Collections.Generic.HashSet<Type>();
        private static System.Collections.Generic.HashSet<(Type,Type)> sign2Dict = new System.Collections.Generic.HashSet<(Type, Type)>();
        private static System.Collections.Generic.HashSet<(Type,Type,Type)> sign3Dict = new System.Collections.Generic.HashSet<(Type, Type, Type)>();
#endif
        private static System.Collections.Generic.HashSet<string> lateUpdateEvents = new System.Collections.Generic.HashSet<string>();
        private static int lateUpdateFrame = 0;
        class EventSignal : AbstractDataSignal<String>
        {

        }

        class EventSignal<T> : AbstractDataSignal<String, T>
        {

        }

        class EventSignal<T1, T2> : AbstractDataSignal<String, T1, T2>
        {

        }

        class EventSignal<T1, T2, T3> : AbstractDataSignal<String, T1, T2, T3>
        {

        }

        public static void Register<T>()
        {
#if SIGNAL_TYPE_CHECK
            sign1Dict.Add(typeof(T));
#endif
        }

        public static void Register<T1, T2>()
        {
#if SIGNAL_TYPE_CHECK
            sign2Dict.Add((typeof(T1), typeof(T2)));
#endif
        }

        public static void Register<T1, T2, T3>()
        {
#if SIGNAL_TYPE_CHECK
            sign3Dict.Add((typeof(T1), typeof(T2), typeof(T3)));
#endif
        }

        public static void EnableLateUpdate(string key)
        {
            lateUpdateEvents.Add(key);
        }

        /// <summary>
        /// frame前面的全部运行.
        /// </summary>
        /// <param name="frame"></param>
        public static void ApplyLateUpdate(int frame) 
        { 
            
        }

        public static void RemoveListener(Delegate listener)
        {
            Signals.RemoveHandler(listener);
        }

        /// <summary>Removes only the named binding using the signal's existing removal method.</summary>
        public static void RemoveListener(string eventName, Action listener)
        {
            Signals.Get<EventSignal>().RemoveListener(eventName, listener);
        }

        public static void RemoveListener(SimpleEventID eventId, Action listener)
        {
            RemoveListener(GetEventName(eventId), listener);
        }

        public static void RemoveListener<T>(string eventName, Action<T> listener)
        {
            Signals.Get<EventSignal<T>>().RemoveListener(eventName, listener);
        }

        public static void RemoveListener<T>(SimpleEventID eventId, Action<T> listener)
        {
            RemoveListener(GetEventName(eventId), listener);
        }

        public static void RemoveListener<T1, T2>(string eventName, Action<T1, T2> listener)
        {
            Signals.Get<EventSignal<T1, T2>>().RemoveListener(eventName, listener);
        }

        public static void RemoveListener<T1, T2>(SimpleEventID eventId, Action<T1, T2> listener)
        {
            RemoveListener(GetEventName(eventId), listener);
        }

        public static void RemoveListener<T1, T2, T3>(string eventName, Action<T1, T2, T3> listener)
        {
            Signals.Get<EventSignal<T1, T2, T3>>().RemoveListener(eventName, listener);
        }

        public static void RemoveListener<T1, T2, T3>(SimpleEventID eventId, Action<T1, T2, T3> listener)
        {
            RemoveListener(GetEventName(eventId), listener);
        }

        public static void RemoveByTag(string tag)
        {
            Signals.RemoveHandlersByTag(tag);
        }

        public static bool HasInstanceOfTag(string tag)
        {
            return Signals.HasInstanceOfTag(tag);
        }

        private static string GetEventName(SimpleEventID eventId)
        {
            return eventId.ToString();
        }

        public static void Dispatch(string eventName)
        {
            Signals.Get<EventSignal>().Dispatch(eventName);
        }

        public static void Dispatch(SimpleEventID eventId)
        {
            Dispatch(GetEventName(eventId));
        }

        public static void Dispatch<T>(string eventName, T param)
        {
#if SIGNAL_TYPE_CHECK
            if (sign1Dict.Contains(typeof(T)))
            {
                throw new Exception("Do Not Support");
            }
#endif

            Signals.Get<EventSignal<T>>().Dispatch(eventName, param);
        }

        public static void Dispatch<T>(SimpleEventID eventId, T param)
        {
            Dispatch(GetEventName(eventId), param);
        }

        public static void Dispatch<T1, T2>(string eventName, T1 param1, T2 param2)
        {
#if SIGNAL_TYPE_CHECK
            if (sign2Dict.Contains((typeof(T1), typeof(T2))))
            {
                throw new Exception("Do Not Support");
            }
#endif
            Signals.Get<EventSignal<T1, T2>>().Dispatch(eventName, param1, param2);
        }

        public static void Dispatch<T1, T2>(SimpleEventID eventId, T1 param1, T2 param2)
        {
            Dispatch(GetEventName(eventId), param1, param2);
        }

        public static void Dispatch<T1, T2, T3>(string eventName, T1 param1, T2 param2, T3 param3)
        {
#if SIGNAL_TYPE_CHECK
            if (sign3Dict.Contains((typeof(T1), typeof(T2), typeof(T3))))
            {
                throw new Exception("Do Not Support");
            }
#endif
            Signals.Get<EventSignal<T1, T2, T3>>().Dispatch(eventName, param1, param2, param3);
        }

        public static void Dispatch<T1, T2, T3>(SimpleEventID eventId, T1 param1, T2 param2, T3 param3)
        {
            Dispatch(GetEventName(eventId), param1, param2, param3);
        }

        public static Delegate AddListener(string eventName, Action listener)
        {
            return Signals.Get<EventSignal>().AddListener(eventName, listener);
        }

        public static Delegate AddListener(SimpleEventID eventId, Action listener)
        {
            return AddListener(GetEventName(eventId), listener);
        }

        public static Delegate AddListener<T>(string eventName, Action<T> listener)
        {
#if SIGNAL_TYPE_CHECK
            if (sign1Dict.Contains(typeof(T)))
            {
                throw new Exception("Do Not Support");
            }
#endif
            return Signals.Get<EventSignal<T>>().AddListener(eventName, listener);
        }

        public static Delegate AddListener<T>(SimpleEventID eventId, Action<T> listener)
        {
            return AddListener(GetEventName(eventId), listener);
        }

        public static Delegate AddListener<T1, T2>(string eventName, Action<T1, T2> listener)
        {
#if SIGNAL_TYPE_CHECK
            if (sign2Dict.Contains((typeof(T1), typeof(T2)))){
                throw new Exception("Do Not Support");
            }
#endif
            return Signals.Get<EventSignal<T1, T2>>().AddListener(eventName, listener);
        }

        public static Delegate AddListener<T1, T2>(SimpleEventID eventId, Action<T1, T2> listener)
        {
            return AddListener(GetEventName(eventId), listener);
        }

        public static Delegate AddListener<T1, T2, T3>(string eventName, Action<T1, T2, T3> listener)
        {
#if SIGNAL_TYPE_CHECK
            if (sign3Dict.Contains((typeof(T1), typeof(T2), typeof(T3))))
            {
                throw new Exception("Do Not Support");
            }
#endif
            return Signals.Get<EventSignal<T1, T2, T3>>().AddListener(eventName, listener);
        }

        public static Delegate AddListener<T1, T2, T3>(SimpleEventID eventId, Action<T1, T2, T3> listener)
        {
            return AddListener(GetEventName(eventId), listener);
        }

        public static Delegate AddListener(string eventName, Action listener,string tag)
        {
            return Signals.Get<EventSignal>().AddListener(eventName, listener, tag);
        }

        public static Delegate AddListener(SimpleEventID eventId, Action listener, string tag)
        {
            return AddListener(GetEventName(eventId), listener, tag);
        }

        public static Delegate AddListener<T>(string eventName, Action<T> listener, string tag)
        {
            return Signals.Get<EventSignal<T>>().AddListener(eventName, listener, tag);
        }

        public static Delegate AddListener<T>(SimpleEventID eventId, Action<T> listener, string tag)
        {
            return AddListener(GetEventName(eventId), listener, tag);
        }

        public static Delegate AddListener<T1, T2>(string eventName, Action<T1, T2> listener, string tag)
        {
            return Signals.Get<EventSignal<T1, T2>>().AddListener(eventName, listener, tag);
        }

        public static Delegate AddListener<T1, T2>(SimpleEventID eventId, Action<T1, T2> listener, string tag)
        {
            return AddListener(GetEventName(eventId), listener, tag);
        }

        public static Delegate AddListener<T1, T2, T3>(string eventName, Action<T1, T2, T3> listener, string tag)
        {
            return Signals.Get<EventSignal<T1, T2, T3>>().AddListener(eventName, listener, tag);
        }

        public static Delegate AddListener<T1, T2, T3>(SimpleEventID eventId, Action<T1, T2, T3> listener, string tag)
        {
            return AddListener(GetEventName(eventId), listener, tag);
        }
    }
}
