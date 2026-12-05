using System;
using System.Collections;
using System.Collections.Generic;
using ScheduleOne.Core;
using ScheduleOne.DevUtilities;
using ScheduleOne.Persistence;
using ScheduleOne.Preferences;
using ScheduleOne.UI;
using Unity.XGamingRuntime;
using Unity.XGamingRuntime.Interop;
using UnityEngine;
using UnityEngine.Networking;

namespace ScheduleOne.Xbox;
[RequireComponent(typeof(XboxLobbyService))]
public class XboxManager : PersistentSingleton<XboxManager>
{
    private const float WaitSecondsBeforeSuspension;
    private XUserLocalId _localUserId;
    private XUserDeviceAssociationChangedRegistrationToken _deviceAssocToken;
    private XboxLobbyService _xboxMPM;
    private XblContextHandle _XblContext;
    private bool _initialised;
    private string _saveFolderPath;
    private bool _xblReady;
    private bool _findingController;
    private bool _controllerUnpairedFromUs;
    private const uint AchievementPageSize;
    private const int HR_NOT_MODIFIED;
    private readonly Dictionary<string, XblAchievement> _achievements;
    private readonly Dictionary<string, uint> _pendingProgress;
    private readonly HashSet<string> _unlockedIds;
    private bool _achievementsLoaded;
    private bool _loadingAchievements;
    public XUserHandle LocalUser { get; private set; }
    public ulong LocalXuid { get; private set; }
    public string LocalGamertag { get; private set; }
    public Texture2D LocalAvatar { get; private set; }
    public XboxLobbyService XboxLobbyService => _xboxMPM;
    public EXboxDeviceState CurrentDeviceState { get; private set; }
    public bool XblReady => _xblReady;
    public bool Initialised => _initialised;
    public string SaveFolderPath => _saveFolderPath;
    public bool AchievementsLoaded => _achievementsLoaded;

    public event Action OnSuspended;
    public event Action OnSuspending;
    public event Action OnConstrained;
    public event Action OnResumedFromSuspension;
    public event Action OnResumedFromConstrained;
    public event Action OnAchievementsLoaded;
    public event Action<string> OnAchievementUnlocked;
    protected override void Awake();
    private void Update();
    private void SetEvents();
    private IEnumerator DoInitialisationRoutine();
    private void RegisterForDeviceAssociation();
    private IEnumerator GetSaveGameFiles();
    private void LoadLocalUserInfo();
    public void FetchRemoteAvatar(ulong xuid, Texture2D target);
    private IEnumerator DownloadAvatar(string url, Texture2D target);
    public void UnlockAchievement(AchievementManager.EAchievement achievement);
    public void SetAchievementProgress(AchievementManager.EAchievement achievement, uint percentComplete);
    public void SetAchievementProgress(string achievementId, uint percentComplete);
    public bool IsAchievementUnlocked(string achievementId);
    public IReadOnlyCollection<XblAchievement> GetAchievements();
    private void SendAchievementUpdate(string achievementId, uint percentComplete);
    private void MarkUnlockedLocally(string achievementId);
    private void LoadAchievements();
    private void OnAchievementPageReceived(int hr, XblAchievementsResultHandle result);
    private void FlushPendingAchievements();
    private int ConvertAchievementToId(AchievementManager.EAchievement achievement);
    public bool HasUnlockedAchievement(AchievementManager.EAchievement achievement);
    private void OnDeviceAssociationChanged(IntPtr context, ref XUserDeviceAssociationChange change);
    public void OnSuspendingEvent();
    private void OnResumeFromSuspensionEvent(double secondsSuspended);
    private void OnApplicationFocus(bool isFocus);
    public IEnumerator FindControllerForUserRoutine(Action<bool> onDone = null);
    private void ValidateController();
    private void OnControllerDisconnected();
    private IEnumerator DoWaitBeforeSuspensionRoutine();
    private IEnumerator DoResumeFromSuspensionRoutine();
    private void OnResourceAvailabilityChangedEvent(bool amConstrained);
    protected override void OnDestroy();
    [Button]
    public void TriggerDummyAchievement();
}