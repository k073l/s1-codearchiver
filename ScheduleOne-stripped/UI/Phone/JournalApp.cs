using System;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Quests;
using TMPro;
using UnityEngine;

namespace ScheduleOne.UI.Phone;
public class JournalApp : App<JournalApp>
{
    [Header("References")]
    public RectTransform EntryContainer;
    public TextMeshProUGUI NoTasksLabel;
    public TextMeshProUGUI NoDetailsLabel;
    public RectTransform DetailsPanelContainer;
    [Header("Entry prefabs")]
    public GameObject GenericEntry;
    [Header("Details panel prefabs")]
    public GameObject GenericDetailsPanel;
    [Header("Quest Entry prefab")]
    public GameObject GenericQuestEntry;
    [Header("HUD entry prefabs")]
    public QuestHUDUI QuestHUDUIPrefab;
    public QuestEntryHUDUI QuestEntryHUDUIPrefab;
    protected Quest currentDetailsPanelQuest;
    protected RectTransform currentDetailsPanel;
    protected override void Awake();
    protected override void Start();
    public override void SetOpen(bool open);
    protected override void Update();
    private void RefreshDetailsPanel();
    protected override void OnDestroy();
    protected virtual void MinPass();
}