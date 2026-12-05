using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FishNet;
using ScheduleOne.DevUtilities;
using ScheduleOne.Persistence.Datas;
using ScheduleOne.Platform;
using ScheduleOne.UI.MainMenu;
using UnityEngine;
using UnityEngine.Events;

namespace ScheduleOne.Persistence;
public class SaveManager : PersistentSingleton<SaveManager>
{
    public const string MAIN_SCENE_NAME;
    public const string MENU_SCENE_NAME;
    public const string TUTORIAL_SCENE_NAME;
    public const int SAVES_PER_FRAME;
    public const string SAVE_FILE_EXTENSION;
    public const int SAVE_SLOT_COUNT;
    public const string SAVE_GAME_PREFIX;
    public const bool DEBUG;
    public const bool PRETTY_PRINT;
    private const float SteamworksInitTimeout;
    private static bool SaveError;
    public List<ISaveable> Saveables;
    public List<IBaseSaveable> BaseSaveables;
    [Header("References")]
    public RectTransform WriteIssueDisplay;
    [Header("Events")]
    public UnityEvent onSaveStart;
    public UnityEvent onSaveComplete;
    private List<ISaveable> CompletedSaveables;
    private List<SaveRequest> QueuedSaveRequests;
    private List<string> _approvedBaseLevelPaths;
    public bool IsSaving { get; protected set; }
    public float SecondsSinceLastSave { get; protected set; }
    public string UserSavePath { get; private set; } = string.Empty;
    public string SaveGamesFolderPath => UserSavePath;
    public bool IsUserSavePathInitialized => !string.IsNullOrEmpty(UserSavePath);
    private string _backupFolderPath => Path.Combine(UserSavePath, "Backups");

    public event Action OnUserSavePathInitialized;
    public static void ReportSaveError();
    protected override void Awake();
    private void SetupUserSavePath();
    private void SetUserSavePath(string path);
    protected override void Start();
    public static bool HasWritePermissionOnDirectory(string path);
    private void Update();
    public void Save();
    public void Save(string saveFolderPath);
    private void ClearBaseLevelOutdatedSaves(string saveFolderPath);
    public void CompleteSaveable(ISaveable saveable);
    public void ClearCompletedSaveable(ISaveable saveable);
    public void CreateSaveBackup(SaveInfo saveInfo);
    public void RegisterSaveable(ISaveable saveable);
    public void QueueSaveRequest(SaveRequest request);
    public void DequeueSaveRequest(SaveRequest request);
    public static string StripExtensions(string filePath);
    public static string MakeFileSafe(string fileName);
    private void Clean();
    public void DisablePlayTutorial(SaveInfo info);
    public static string SanitizeFileName(string fileName);
}