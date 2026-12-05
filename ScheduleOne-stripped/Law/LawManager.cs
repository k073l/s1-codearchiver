using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Map;
using ScheduleOne.NPCs.Behaviour;
using ScheduleOne.Persistence;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Police;
using ScheduleOne.Vehicles;
using UnityEngine;
using UnityEngine.Events;

namespace ScheduleOne.Law;
public class LawManager : Singleton<LawManager>
{
    public const int OfficerDispatchMin;
    public const int OfficerDispatchMax;
    public static float DISPATCH_VEHICLE_USE_THRESHOLD;
    [SerializeField]
    private EnumLocalizedStringReferencer<EPursuitLevel> _pursuitLevelNames;
    protected override void Awake();
    protected override void Start();
    protected override void OnDestroy();
    private void ClearOfficers();
    public void PoliceCalled(Player target, Crime crime);
    public PatrolGroup StartFootpatrol(FootPatrolRoute route, int requestedMembers);
    public PoliceOfficer StartVehiclePatrol(VehiclePatrolRoute route);
    public string GetLocalizedPursuitLevelName(EPursuitLevel pursuitLevel);
}