using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace ScheduleOne.Preferences;
public sealed class JsonFileBackend : IPrefsBackend
{
    private readonly struct Entry
    {
        public readonly string Type;
        public readonly string Value;
        public Entry(string type, string value);
    }

    [Serializable]
    private sealed class EntryData
    {
        public string key;
        public string type;
        public string value;
    }

    [Serializable]
    private sealed class FileData
    {
        public int version;
        public List<EntryData> entries;
    }

    private const string FolderName;
    private const string FileName;
    private const string TempSuffix;
    private const string CorruptSuffix;
    private const int FormatVersion;
    private const string TypeInt;
    private const string TypeFloat;
    private const string TypeString;
    private readonly Dictionary<string, Entry> _entries;
    private readonly HashSet<string> _keysChangedBeforeReady;
    private string _filePath;
    private bool _isDirty;
    private bool _deleteAllBeforeReady;
    public bool IsReady { get; private set; }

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
    private bool TryGetRaw(string key, string type, out string raw);
    private void Put(string key, string type, string value);
    private void MergeFromFile(FileData data);
    private string Serialize();
    private static FileData ReadFile(string path);
    private static void KeepCorruptCopy(string path);
    private static void WriteAtomic(string path, string json);
    private static string GetKeyToCheck(string key);
}