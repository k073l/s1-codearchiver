using FishNet;
using ScheduleOne.Police;
using ScheduleOne.Vehicles;
using ScheduleOne.Vehicles.AI;
using UnityEngine;

namespace ScheduleOne.NPCs.Behaviour;
public class VehiclePatrolBehaviour : Behaviour
{
    private const float MaxConsecutiveVehiclePathingFailures;
    private const float DistanceToEnterVehicle;
    private const float ProgressionThreshold;
    private LandVehicle _vehicle;
    private VehiclePatrolRoute _route;
    private int _currentWaypoint;
    private int _consecutiveVehiclePathingFailures;
    private bool NetworkInitialize___EarlyScheduleOne_002ENPCs_002EBehaviour_002EVehiclePatrolBehaviourAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002ENPCs_002EBehaviour_002EVehiclePatrolBehaviourAssembly_002DCSharp_002Edll_Excuted;
    private bool _isDriving => (Object)(object)_vehicle.OccupantNPCs[0] == (Object)(object)base.Npc;
    private VehicleAgent _agent => _vehicle.Agent;

    public void AssignVehicle(LandVehicle vehicle);
    public void SetRoute(VehiclePatrolRoute route);
    public override void Activate();
    public override void Resume();
    public override void Pause();
    public override void Deactivate();
    private void StartPatrol();
    public override void OnActiveTick();
    private Vector3 GetVehicleEntryPoint();
    private void DriveTo(Vector3 location);
    protected override void WalkCallback(NPCMovement.WalkResult result);
    private void NavigationCallback(VehicleAgent.ENavigationResult status);
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    public override void Awake();
}