using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FishNet;
using Pathfinding;
using ScheduleOne.DevUtilities;
using ScheduleOne.Math;
using ScheduleOne.NPCs;
using ScheduleOne.PlayerScripts;
using UnityEngine;

namespace ScheduleOne.Vehicles.AI;
[RequireComponent(typeof(LandVehicle))]
public class VehicleAgent : MonoBehaviour
{
    public enum ENavigationResult
    {
        Failed,
        Complete,
        Stopped
    }

    public enum EAgentStatus
    {
        Inactive,
        MovingToRoad,
        OnRoad
    }

    public enum EPathGroupStatus
    {
        Inactive,
        Calculating
    }

    public enum ESweepType
    {
        FL,
        FR,
        RL,
        RR
    }

    public delegate void NavigationCallback(ENavigationResult status);
    public const string VehicleGraphName;
    public const string RoadNodesGraphName;
    private const float MaxDistanceFromPath;
    private const float MaxDistanceFromPathWhenReversing;
    private static float MinRenavigationRate;
    private const float Steer_P;
    private const float Steer_I;
    private const float Steer_D;
    private const float Throttle_P;
    private const float Throttle_I;
    private const float Throttle_D;
    private const float ObstacleMinRange;
    private const float ObstacleMaxRange;
    private const float MaxSteerAngleOverride;
    private const float InfrequentUpdateRate;
    private const float KinematicModeRotationSpeed;
    private const float KinematicModeSpeedMultiplier;
    private static readonly string[] KinematicModeObstacleLayers;
    private const float WheelSweepSphereCastRadius;
    private const int CastHitBufferSize;
    private const float MaxReverseDuration;
    private const float DestinationDistanceSlowThreshold;
    private const float DestinationArrivalThreshold;
    private static readonly string[] WheelSweepCollisionLayers;
    public bool DEBUG_MODE;
    public DriveFlags Flags;
    [Header("Seekers")]
    [SerializeField]
    protected Seeker roadSeeker;
    [SerializeField]
    protected Seeker generalSeeker;
    [Header("References")]
    [SerializeField]
    protected Transform CTE_Origin;
    [SerializeField]
    protected Transform FrontAxlePosition;
    [SerializeField]
    protected Transform RearAxlePosition;
    [Header("Sensors")]
    [SerializeField]
    protected Sensor sensor_FL;
    [SerializeField]
    protected Sensor sensor_FM;
    [SerializeField]
    protected Sensor sensor_FR;
    [SerializeField]
    protected Sensor sensor_RR;
    [SerializeField]
    protected Sensor sensor_RL;
    private Sensor[] sensors;
    [Header("Sweeping")]
    [SerializeField]
    protected Transform sweepOrigin_FL;
    [SerializeField]
    protected Transform sweepOrigin_FR;
    [SerializeField]
    protected Transform sweepOrigin_RL;
    [SerializeField]
    protected Transform sweepOrigin_RR;
    [SerializeField]
    protected Wheel leftWheel;
    [SerializeField]
    protected Wheel rightWheel;
    protected const float sweepSegment;
    [Header("Path following")]
    protected float sampleStepSizeMin;
    protected float sampleStepSizeMax;
    protected int aheadPointSamples;
    [Header("Steer settings")]
    [SerializeField]
    protected float steerTargetFollowRate;
    private SteerPID steerPID;
    [Header("Turning speed reduction")]
    protected float turnSpeedReductionMinRange;
    protected float turnSpeedReductionMaxRange;
    protected float turnSpeedReductionDivisor;
    private float minTurnSpeedReductionAngleThreshold;
    private float minTurningSpeed;
    [Header("Throttle")]
    [SerializeField]
    protected float throttleMin;
    [SerializeField]
    protected float throttleMax;
    private PID throttlePID;
    public static float UnmarkedSpeed;
    public static float ReverseSpeed;
    private ValueTracker speedReductionTracker;
    [Header("Pursuit Mode")]
    public bool PursuitModeEnabled;
    public Transform PursuitTarget;
    public float PursuitDistanceUpdateThreshold;
    private Vector3 PursuitTargetLastPosition;
    [Header("Stuck Detection")]
    public VehicleTeleporter Teleporter;
    public PositionHistoryTracker PositionHistoryTracker;
    public float StuckTimeThreshold;
    public int StuckSamples;
    public float StuckDistanceThreshold;
    protected NavigationCallback storedNavigationCallback;
    protected SpeedZone currentSpeedZone;
    private LayerMask _groundMask;
    private LayerMask _kinematicModeObstacleLayerMask;
    private LayerMask _wheelSweepCollisionMask;
    protected LandVehicle vehicle;
    protected float wheelbase;
    protected float wheeltrack;
    protected float vehicleLength;
    protected float vehicleWidth;
    protected float turnRadius;
    protected float sweepTrack;
    private float wheelBottomOffset;
    protected float targetSpeed;
    protected float targetSteerAngle_Normalized;
    private static readonly RaycastHit[] _castHitBuffer;
    private bool _frontSweepCached;
    private float _frontSweepCachedDistance;
    private float _frontSweepHitDist_FL;
    private float _frontSweepHitDist_FR;
    protected PathSmoothingUtility.SmoothedPath path;
    private float timeOnLastNavigationCall;
    private float sweepTestFailedTime;
    private NavigationSettings currentNavigationSettings;
    private Coroutine navigationCalculationRoutine;
    private Coroutine reverseCoroutine;
    public bool AutoDriving { get; protected set; }
    public bool KinematicMode => vehicle.Rb.isKinematic;
    public bool IsReversing => reverseCoroutine != null;
    public Vector3 TargetLocation { get; protected set; } = Vector3.zero;
    protected float sampleStepSize => Mathf.Lerp(sampleStepSizeMin, sampleStepSizeMax, Mathf.Clamp01(vehicle.Speed_Kmh / vehicle.TopSpeed));
    protected float turnSpeedReductionRange => Mathf.Lerp(turnSpeedReductionMinRange, turnSpeedReductionMaxRange, Mathf.Clamp(vehicle.Speed_Kmh / vehicle.TopSpeed, 0f, 1f));
    protected float maxSteerAngle => vehicle.ActualMaxSteeringAngle;
    private Vector3 frontOfVehiclePosition => ((Component)this).transform.position + ((Component)this).transform.forward * vehicleLength / 2f;
    public bool NavigationCalculationInProgress => navigationCalculationRoutine != null;
    private float timeSinceLastNavigationCall => Time.timeSinceLevelLoad - timeOnLastNavigationCall;

    private void Awake();
    protected virtual void Start();
    private void InitializeVehicleData();
    protected virtual void FixedUpdate();
    protected void InfrequentUpdate();
    protected void LateUpdate();
    protected void UpdateKinematic(float deltaTime);
    private Vector3 GetAxleGroundHit(bool front);
    private void UpdateSweep(float tick);
    private void UpdateSpeedReduction();
    private void UpdatePursuitMode();
    private void UpdateStuckDetection();
    private void CheckDistanceFromPath();
    protected virtual void RefreshSpeedZone();
    protected virtual void UpdateSpeed();
    protected void UpdateSteering();
    public void Navigate(Vector3 location, NavigationSettings settings = null, NavigationCallback callback = null);
    private void NavigationCalculationCallback(NavigationUtility.ENavigationCalculationResult result, PathSmoothingUtility.SmoothedPath _path);
    private void EndDriving();
    public void StopNavigating();
    public void RecalculateNavigation();
    private float GetObstacleDetectionRange();
    private void GetFrontSweepDistances(float requiredDistance, out float hitDist_FL, out float hitDist_FR);
    public bool GetWheelSweepCollision(ESweepType sweep, float steerAngle, bool reverse, out float hitDistance, out RaycastHit hit, float maxDistance = float.MaxValue);
    public void StartReverse();
    public IEnumerator Reverse();
    private void StopReversing();
    public bool IsOnVehicleGraph();
    private float GetDistanceFromVehicleGraph();
    private bool GetForwardObstacle(float range, LayerMask layers, out Vector3 hitPoint, out float hitDistance);
    public bool GetIsStuck();
}