using ScheduleOne.DevUtilities;
using ScheduleOne.Variables;
using UnityEngine;

namespace ScheduleOne.Quests;
public class Quest_OnTheGrind : Quest
{
    private int TotalDealsRequired;
    public QuestEntry CompleteDealsEntry;
    public override void Begin(bool network = true);
    protected override void OnUncappedMinPass();
    private void UpdateCounter();
}