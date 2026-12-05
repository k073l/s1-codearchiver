using UnityEngine;

namespace ScheduleOne.Preferences;
public sealed class PlayerPrefsBackend : IPrefsBackend
{
    public bool IsReady => true;

    public bool Initialize(string folderPath);
    public bool UpdateSavePath(string folderPath);
    public void Unload();
    public bool HasKey(string key);
    public int GetInt(string key, int defaultValue);
    public float GetFloat(string key, float defaultValue);
    public string GetString(string key, string defaultValue);
    public void SetInt(string key, int value);
    public void SetFloat(string key, float value);
    public void SetString(string key, string value);
    public void DeleteKey(string key);
    public void DeleteAll();
    public void Save();
}