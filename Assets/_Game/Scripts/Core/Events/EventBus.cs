using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Events
{
    public static class EventBus
    {
        private static readonly Dictionary<Type, object> eventDic = new();

        // =========================
        // Subscribe
        // =========================

        public static void Subscribe<T>(Action<T> callback)
            where T : struct, IGameEvent
        {
            Type type = typeof(T);

            if (eventDic.TryGetValue(type, out object existing))
            {
                eventDic[type] = (Action<T>)existing + callback;
            }
            else
            {
                eventDic[type] = callback;
            }
        }

        // =========================
        // Unsubscribe
        // =========================

        public static void Unsubscribe<T>(Action<T> callback)
            where T : struct, IGameEvent
        {
            Type type = typeof(T);

            if (!eventDic.TryGetValue(type, out object existing))
                return;

            Action<T> currentCallback = (Action<T>)existing;

            currentCallback -= callback;

            if (currentCallback == null)
            {
                eventDic.Remove(type);
            }
            else
            {
                eventDic[type] = currentCallback;
            }
        }

        // =========================
        // Raise (Publish event)
        // =========================

        public static void Raise<T>(T gameEvent)
            where T : struct, IGameEvent
        {
            Type type = typeof(T);

            if (!eventDic.TryGetValue(type, out object existing))
                return;

            try
            {
                Action<T> callback = (Action<T>)existing;
                callback?.Invoke(gameEvent);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        // =========================
        // Clear
        // =========================

        public static void Clear()
        {
            eventDic.Clear();
        }
    }
}
