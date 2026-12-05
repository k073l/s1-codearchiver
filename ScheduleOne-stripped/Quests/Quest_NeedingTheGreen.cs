using FishNet;
using ScheduleOne.DevUtilities;
using ScheduleOne.Money;

namespace ScheduleOne.Quests;
public class Quest_NeedingTheGreen : Quest
{
    private const float LifetimeEarningsRequirement;
    public Quest[] PrerequisiteQuests;
    public QuestEntry EarnEntry;
    public override void Begin(bool network = true);
    protected override void OnUncappedMinPass();
    private void UpdateCounter();
}