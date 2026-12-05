using ScheduleOne.Economy;
using ScheduleOne.Money;

namespace ScheduleOne.Quests;
public class Quest_MovingUp : Quest
{
    private const int RequiredCustomerCount;
    private const int RequiredMoneySaved;
    public QuestEntry ReachCustomersEntry;
    public QuestEntry SaveMoneyEntry;
    protected override void Awake();
    public override void Begin(bool network = true);
    protected override void OnUncappedMinPass();
    private void UpdateCounter();
}