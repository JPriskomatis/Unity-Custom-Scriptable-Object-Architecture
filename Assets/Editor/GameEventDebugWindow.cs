
using UnityEditor;
using UnityEngine;

public class GameEventDebugWindow : EditorWindow
{
    private Vector2 scrollPosition;

    [MenuItem("Tools/Game Events/Debug Window")]
    public static void ShowWindow()
    {
        GetWindow<GameEventDebugWindow>("Event Debugger");
    }

    private void OnEnable()
    {
        GameEventDebugSettings.OnLogAdded += Repaint;
        EditorApplication.update += Repaint;
    }

    private void OnDisable()
    {
        GameEventDebugSettings.OnLogAdded -= Repaint;
        EditorApplication.update -= Repaint;
    }

    private void OnGUI()
    {
        GUILayout.Space(5);

        EditorGUILayout.LabelField(
            "GAME EVENT MONITOR",
            EditorStyles.boldLabel
        );

        GUILayout.Space(5);

        GameEventDebugSettings.DebugEnabled =
            EditorGUILayout.Toggle(
                "Enable Event Debugging",
                GameEventDebugSettings.DebugEnabled
            );

        GameEventDebugSettings.PauseLogging =
            EditorGUILayout.Toggle(
                "Pause Logging",
                GameEventDebugSettings.PauseLogging
            );

        GUILayout.Space(5);

        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.LabelField(
            $"Events Logged: {GameEventDebugSettings.Logs.Count}",
            EditorStyles.boldLabel
        );

        if (GUILayout.Button("Clear Logs", GUILayout.Width(90)))
        {
            GameEventDebugSettings.ClearLogs();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        for (int i = GameEventDebugSettings.Logs.Count - 1; i >= 0; i--)
        {
            DrawLog(GameEventDebugSettings.Logs[i]);
        }

        EditorGUILayout.EndScrollView();
    }

    private void DrawLog(EventLogEntry entry)
    {
        EditorGUILayout.BeginVertical("box");

        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.LabelField(
            entry.EventName,
            EditorStyles.boldLabel
        );

        GUILayout.FlexibleSpace();

        EditorGUILayout.LabelField(
            $"Frame {entry.Frame}",
            GUILayout.Width(75)
        );

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.LabelField(
            $"Sender: {entry.SenderName} ({entry.ComponentName})"
        );

        EditorGUILayout.LabelField($"Scene: {entry.SceneName}");
        EditorGUILayout.LabelField($"Time: {entry.Time:F2}s");
        EditorGUILayout.LabelField($"Value: {entry.Value}");

        if (GUILayout.Button("Select Invoker"))
        {
            if (entry.Sender != null)
            {
                Selection.activeObject = entry.Sender;
                EditorGUIUtility.PingObject(entry.Sender);
            }
        }

        EditorGUILayout.EndVertical();
    }
}
