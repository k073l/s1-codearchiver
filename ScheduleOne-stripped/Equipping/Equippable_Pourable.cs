using ScheduleOne.DevUtilities;
using ScheduleOne.Growing;
using ScheduleOne.Interaction;
using ScheduleOne.Management;
using ScheduleOne.PlayerScripts;
using ScheduleOne.PlayerTasks;
using UnityEngine;

namespace ScheduleOne.Equipping;
public abstract class Equippable_Pourable : Equippable_Viewmodel
{
    private const float InteractionRange;
    [SerializeField]
    public Pourable PourablePrefab;
    protected virtual void Awake();
    protected override void Update();
    protected virtual string GetInteractionLabel();
    protected abstract void StartPourTask(GrowContainer growContainer);
    protected virtual bool CanPour(GrowContainer growContainer, out string reason);
}