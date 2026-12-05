namespace ScheduleOne.NPCs.Behaviour;
public enum EMoveItemInvalidReason
{
    None,
    RouteIsNull,
    EntitiesAreNull,
    ItemIsNullOrEmpty,
    NpcInventoryFull,
    DestinationHasNoCapacity,
    CannotGetToDestination,
    CannotGetToSource
}