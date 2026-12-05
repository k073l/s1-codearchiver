using System;
using System.Collections.Generic;
using System.Linq;
using FishNet;
using ScheduleOne.Core;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Levelling;
using ScheduleOne.Localization;
using ScheduleOne.Map;
using ScheduleOne.Persistence;
using ScheduleOne.Persistence.Datas;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Tools;
using ScheduleOne.UI;
using ScheduleOne.UI.Phone;
using ScheduleOne.UI.Phone.Map;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace ScheduleOne.Quests;
[Serializable]
public class Quest : MonoBehaviour, IGUIDRegisterable
{
    public const int CriticalExpiryThreshold;
    public static List<Quest> Quests;
    public static Quest HoveredQuest;
    public static List<Quest> ActiveQuests;
    [Header("Basic Settings")]
    [SerializeField]
    private SmartLocalizedString _localizedTitle;
    [SerializeField]
    private SmartLocalizedString _localizedDescription;
    public string StaticGUID;
    [Header("Other Settings")]
    public bool TrackOnBegin;
    public EExpiryVisibility ExpiryVisibility;
    public bool PlayQuestCompleteSound;
    public int CompletionXP;
    [Header("Entries")]
    public bool AutoStartFirstEntry;
    public List<QuestEntry> Entries;
    public bool AutoCompleteOnAllEntriesComplete;
    [Header("UI")]
    public RectTransform IconPrefab;
    [Header("PoI Settings")]
    public GameObject PoIPrefab;
    [Header("Events")]
    public UnityEvent onQuestBegin;
    public UnityEvent<EQuestState> onQuestEnd;
    public UnityEvent onActiveState;
    public UnityEvent<bool> onTrackChange;
    public UnityEvent onComplete;
    public UnityEvent onInitialComplete;
    [Header("Reminders")]
    public bool ShouldSendExpiryReminder;
    public bool ShouldSendExpiredNotification;
    protected RectTransform journalEntry;
    protected RectTransform entryTitleRect;
    protected RectTransform trackedRect;
    protected TextMeshProUGUI entryTimeLabel;
    protected Image criticalTimeBackground;
    protected RectTransform detailPanel;
    public Action onHudUICreated;
    private bool expiryReminderSent;
    [HideInInspector]
    [SerializeField]
    [Obsolete]
    private string title;
    [HideInInspector]
    [SerializeField]
    [Obsolete]
    protected string Description;
    protected bool autoInitialize;
    public EQuestState State { get; protected set; }
    public Guid GUID { get; protected set; }
    public bool IsTracked { get; protected set; }
    public int ActiveEntryCount => Entries.Count(default);
    public string DisplayTitle => _localizedTitle.Output;
    public string DisplayDescription => _localizedDescription.Output;
    public string EnglishTitle => LocalizationSettings.StringDatabase.GetLocalizedString(((LocalizedReference)_localizedTitle.Source).TableReference, ((LocalizedReference)_localizedTitle.Source).TableEntryReference, LocalizationUtility.SourceLocale, (FallbackBehavior)0, Array.Empty<object>());
    public bool Expires { get; protected set; }
    public GameDateTime Expiry { get; protected set; }
    public bool hudUIExists => (Object)(object)hudUI != (Object)null;
    public QuestHUDUI hudUI { get; private set; }

    public event Action<string> OnDisplayTitleChanged;
    private void OnValidate();
    protected virtual void Awake();
    protected virtual void Start();
    public virtual void InitializeQuest(string guid);
    protected virtual bool ShouldQuestShowUI();
    public void ConfigureExpiry(bool expires, GameDateTime expiry);
    [Button]
    public void Begin();
    public virtual void Begin(bool network = true);
    public virtual void Complete(bool network = true);
    public virtual void Fail(bool network = true);
    public virtual void Expire(bool network = true);
    public virtual void Cancel(bool network = true);
    public virtual void End();
    public virtual void SetQuestState(EQuestState state, bool network = true);
    protected virtual bool ShouldShowJournalEntry();
    public virtual void SetQuestEntryState(int entryIndex, EQuestState state, bool network = true);
    protected virtual void OnMinPass();
    protected virtual void OnUncappedMinPass();
    protected virtual void CheckExpiry();
    private void CheckAutoComplete();
    protected virtual bool CanExpire();
    protected void SendExpiryReminder();
    protected void SendExpiredNotification();
    public void SetGUID(Guid guid);
    public void SetTitleReplacement(string key, string value);
    public void SetDescriptionReplacement(string key, string value);
    public virtual void SetIsTracked(bool tracked);
    public virtual void SetupJournalEntry();
    private void DestroyJournalEntry();
    private void JournalEntryClicked();
    private void JournalEntryHoverStart();
    public int GetMinsUntilExpiry();
    public virtual QuestHUDUI SetupHUDUI();
    public void UpdateHUDUI();
    public void DestroyHUDUI();
    public void BopHUDUI();
    public QuestEntry GetFirstActiveEntry();
    public virtual RectTransform CreateDetailDisplay(RectTransform parent);
    public void DestroyDetailDisplay();
    public virtual bool ShouldSave();
    public virtual SaveData GetSaveData();
    public string GetSaveString();
    public virtual void Load(QuestData data);
    public static Quest GetQuest(string questName);
}