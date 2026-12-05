using ScheduleOne.Economy;
using ScheduleOne.Interaction;
using UnityEngine;

namespace ScheduleOne.Doors;
public class DealerStaticDoor : StaticDoor
{
    public Dealer Dealer;
    protected override bool IsKnockValid(out string message);
}