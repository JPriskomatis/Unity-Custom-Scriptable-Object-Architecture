
using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameEventDebugSettings
{
    public static bool DebugEnabled = false;
    public static bool PauseLogging = false;

    public static List<EventLogEntry> Logs = new List<EventLogEntry>();

    public static event Action OnLogAdded;

    public static void Log(
        string eventName,
        UnityEngine.Object sender,
        object value = null)
    {
        if (!DebugEnabled || PauseLogging)
            return;

        EventLogEntry entry = new EventLogEntry
        {
            EventName = eventName,
            Sender = sender,
            SenderName = sender != null ? sender.name : "Unknown",
            ComponentName = sender is Component component
                ? component.GetType().Name
                : sender != null ? sender.GetType().Name : "Unknown",
            SceneName = sender is Component c
                ? c.gameObject.scene.name
                : "Unknown",
            Frame = Time.frameCount,
            Time = Time.time,
            Value = value != null ? value.ToString() : "None"
        };

        Logs.Add(entry);
        OnLogAdded?.Invoke();
    }

    public static void ClearLogs()
    {
        Logs.Clear();
        OnLogAdded?.Invoke();
    }
}

public class EventLogEntry
{
    public string EventName;
    public UnityEngine.Object Sender;
    public string SenderName;
    public string ComponentName;
    public string SceneName;
    public int Frame;
    public float Time;
    public string Value;
}
