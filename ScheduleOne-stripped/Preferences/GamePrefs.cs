using System;
using ScheduleOne.Platform;
using UnityEngine;

namespace ScheduleOne.Preferences;
public static class GamePrefs
{
    private static IPrefsBackend _backend;
    public static bool IsReady => _backend.IsReady;

    public static event Action OnReady;
    public static void WhenReady(Action callback);
    public static void Initialize(string folderPath);
    public static void UpdateSavePath(string folderPath);
    public static void Unload();
    public static bool HasKey(string key);
    public static int GetInt(string key, int defaultValue = 0);
    public static float GetFloat(string key, float defaultValue = 0f);
    public static string GetString(string key, string defaultValue = "");
    public static void SetInt(string key, int value);
    public static void SetFloat(string key, float value);
    public static void SetString(string key, string value);
    public static void DeleteKey(string key);
    public static void DeleteAll();
    public static void Save();
    private static IPrefsBackend CreateBackend();
    private static void RaiseReady();
    public static string GetPlatformPrefix();
}