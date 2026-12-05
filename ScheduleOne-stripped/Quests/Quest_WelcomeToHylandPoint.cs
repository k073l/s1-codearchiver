using FishNet;
using ScheduleOne.DevUtilities;
using ScheduleOne.NPCs.CharacterClasses;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Property;
using UnityEngine;
using UnityEngine.Events;

namespace ScheduleOne.Quests;
public class Quest_WelcomeToHylandPoint : Quest
{
    public QuestEntry ReturnToRVQuest;
    public QuestEntry ReadMessagesQuest;
    public QuestEntry TalkToNelson;
    public RV RV;
    public UncleNelson Nelson;
    [Header("Settings")]
    public float ExplosionMaxDist;
    public float ExplosionMinDist;
    private float cameraLookTime;
    protected override void Awake();
    protected override void OnUncappedMinPass();
    private void Update();
    public void BlowupRV();
    public void SetRVDestroyed();
}