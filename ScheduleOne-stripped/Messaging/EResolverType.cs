namespace ScheduleOne.Messaging;
public enum EResolverType : byte
{
    Literal,
    NPCDialogue,
    PlayerText,
    DealWindow,
    MapRegion,
    Quantity,
    LocalizedString,
    TimeOfDay,
    TimeDuration,
    Item,
    MoneyAmount,
    SupplierStashLocation,
    DeadDropLocation,
    SupplierMeetingLocation,
    DealMeetingLocation,
    List
}