using ScheduleOne.Economy;
using ScheduleOne.GameTime;
using UnityEngine;

namespace ScheduleOne.Quests;
public class Quest_GearingUp : Quest
{
    public QuestEntry WaitForDropEntry;
    public QuestEntry CollectDropEntry;
    public Supplier Supplier;
    private bool setCollectionPosition;
    protected override void Start();
    public override void Begin(bool network = true);
    protected override void OnUncappedMinPass();
    private void UpdateCountdown();
    private void DropReady();
}