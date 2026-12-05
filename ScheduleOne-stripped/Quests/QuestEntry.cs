using System;
using FishNet.Serializing.Helping;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Localization;
using ScheduleOne.Map;
using ScheduleOne.Persistence;
using ScheduleOne.Persistence.Datas;
using ScheduleOne.UI;
using ScheduleOne.UI.Compass;
using ScheduleOne.UI.Phone;
using ScheduleOne.Variables;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.SceneManagement;

namespace ScheduleOne.Quests;
[Serializable]
public class QuestEntry : MonoBehaviour
{
    [Header("Naming")]
    public SmartLocalizedString _localizedTitle;
    [SerializeField]
    protected EQuestState state;
    [Header("Settings")]
    public bool AutoComplete;
    public Conditions AutoCompleteConditions;
    public bool CompleteParentQuest;
    public string EntryAddedIn;
    [Header("PoI Settings")]
    public bool AutoCreatePoI;
    public Transform PoILocation;
    public bool AutoUpdatePoILocation;
    public POI PoI;
    public UnityEvent onStart;
    public UnityEvent onInitialStart;
    public UnityEvent onEnd;
    public UnityEvent onComplete;
    public UnityEvent onInitialComplete;
    private CompassManager.Element compassElement;
    private QuestEntryHUDUI entryUI;
    private RectTransform PoIIcon;
    [Obsolete]
    private string EntryTitle;
    public Quest ParentQuest { get; private set; }
    public string DisplayTitle => _localizedTitle.Output;

    [CodegenExclude]
    public EQuestState State => state;
    public int QuestEntryIndex => ParentQuest.Entries.IndexOf(this);

    protected virtual void Awake();
    protected virtual void Start();
    private void OnValidate();
    public virtual void MinPass();
    public void SetData(QuestEntryData data);
    public void Begin();
    public void Complete();
    public void SetActive(bool network = true);
    public virtual void SetState(EQuestState newState, bool network = true);
    protected virtual bool ShouldShowPoI();
    protected virtual void UpdatePoI();
    public virtual void SetPoIColor(string componentName, string colourName);
    public void SetPoILocation(Vector3 location);
    public void CreatePoI();
    public void DestroyPoI();
    public void CreateCompassElement();
    public void UpdateCompassElement();
    public QuestEntryData GetSaveData();
    private void UpdateName();
    private void EvaluateConditions();
    public void SetTitleReplacement(string key, string value);
    protected virtual void CreateEntryUI();
    public virtual void UpdateEntryUI();
}