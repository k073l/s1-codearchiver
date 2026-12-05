namespace ScheduleOne.Preferences;
public interface IPrefsBackend
{
    bool IsReady { get; }

    bool Initialize(string folderPath);
    bool UpdateSavePath(string folderPath);
    void Unload();
    bool HasKey(string key);
    int GetInt(string key, int defaultValue);
    float GetFloat(string key, float defaultValue);
    string GetString(string key, string defaultValue);
    void SetInt(string key, int value);
    void SetFloat(string key, float value);
    void SetString(string key, string value);
    void DeleteKey(string key);
    void DeleteAll();
    void Save();
}