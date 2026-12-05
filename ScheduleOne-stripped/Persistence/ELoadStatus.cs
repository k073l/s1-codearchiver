namespace ScheduleOne.Persistence;
public enum ELoadStatus
{
    None,
    LoadingScene,
    Initializing,
    LoadingData,
    SpawningPlayer,
    WaitingForHost,
    WaitingForAuth
}