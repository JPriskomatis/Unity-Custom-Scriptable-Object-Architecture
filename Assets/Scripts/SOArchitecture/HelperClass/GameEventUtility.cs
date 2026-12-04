
using UnityEngine;

public static class GameEventUtility
{
    public static void Raise<T>(
        GameEventBase<T> gameEvent,
        T value,
        UnityEngine.Object sender,
        string eventName = "Unknown")
    {
        if (gameEvent == null)
        {
            Debug.LogWarning(
                $"[GameEvent] {eventName} is not assigned!"
            );
            return;
        }

        GameEventDebugSettings.Log(eventName, sender, value);

        gameEvent.Raise(value);
    }

    public static void Raise(
        GameEvent gameEvent,
        UnityEngine.Object sender,
        string eventName = "Unknown")
    {
        if (gameEvent == null)
        {
            Debug.LogWarning(
                $"[GameEvent] {eventName} is not assigned!"
            );
            return;
        }

        GameEventDebugSettings.Log(eventName, sender);

        gameEvent.Raise();
    }
}
