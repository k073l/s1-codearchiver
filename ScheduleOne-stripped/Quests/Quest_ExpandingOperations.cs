using ScheduleOne.DevUtilities;
using ScheduleOne.Economy;
using ScheduleOne.Variables;
using UnityEngine;

namespace ScheduleOne.Quests;
public class Quest_ExpandingOperations : Quest
{
    private const int RequiredGrowTents;
    private const int RequiredCustomers;
    public QuestEntry SetUpGrowTentsEntry;
    public QuestEntry ReachCustomersEntry;
    public override void Begin(bool network = true);
    protected override void OnUncappedMinPass();
    private void UpdateCounter();
}