using System;
using FishNet.Object;
using RootMotion.FinalIK;
using ScheduleOne.DevUtilities;
using ScheduleOne.NPCs;
using ScheduleOne.PlayerScripts;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Serialization;

namespace ScheduleOne.AvatarFramework.Animation;
public class AvatarLookController : MonoBehaviour
{
    private const float CullRangeSqr;
    private const float LookAtPlayerRange;
    private const float EyeContractRange;
    private const float AimIKClampWeight;
    private const float BodyRotationSpeed;
    private const float CameraCheckHeight;
    public bool DEBUG;
    [Header("References")]
    public AimIK Aim;
    public Transform HeadBone;
    public Transform LookOrigin;
    public EyeController Eyes;
    [Header("Settings")]
    public float LookLerpSpeed;
    [SerializeField]
    [FormerlySerializedAs("AutoLookAtPlayer")]
    private bool _autoLookAtPlayer;
    [Tooltip("Frames between decisions on whether to look at the nearest player. Staggered across avatars; the look target itself still updates every frame.")]
    [SerializeField]
    [Range(1f, 15f)]
    private int _lookDecisionInterval;
    [Header("Force Look")]
    public Transform ForceLookTarget;
    public bool ForceLookRotateBody;
    protected NPC _parentNPC;
    protected Player _parentPlayer;
    private Avatar avatar;
    private Transform _avatarTransform;
    private Vector3 lookAtPos;
    private Vector3 lastFrameOffset;
    private bool overrideLookAt;
    private Vector3 overriddenLookTarget;
    private int overrideLookPriority;
    private bool overrideRotateBody;
    private bool blockLookOverrides;
    private float _defaultIKWeight;
    private float _currentIKWeight;
    private float _currentIKWeightStrength;
    private Player nearestPlayer;
    private float nearestPlayerDist;
    private float localPlayerSqrDist;
    private bool _behindCamera;
    private Player _lookAtPlayer;
    private bool _lookingForward;
    private bool _forceLookDecision;
    private int _lookDecisionOffset;
    private Vector3 _headOffsetInLookOrigin;
    private static int s_cameraCacheFrame;
    private static bool s_cameraValid;
    private static Vector3 s_cameraPosition;
    private static Vector3 s_cameraForward;
    private static int s_localPlayerCenterFrame;
    private static Vector3 s_localPlayerCenter;
    private static readonly ProfilerMarker updateLookMarker;
    private static readonly ProfilerMarker cameraCheckMarker;
    private static readonly ProfilerMarker overridesMarker;
    private static readonly ProfilerMarker decisionMarker;
    private static readonly ProfilerMarker targetMarker;
    private static readonly ProfilerMarker aimStateMarker;
    private static readonly ProfilerMarker lerpTargetMarker;
    private static readonly ProfilerMarker eyeLookAtMarker;
    public float BodyRotationSpeedMultiplier { get; set; } = 1f;

    private void Awake();
    private unsafe void UpdateLook();
    private void DecideAutoLook();
    private static void UpdateCameraCache();
    private void SetAimEnabled(bool enabled);
    private void MoveClampWeightTowards(float target);
    private void UpdateNearestPlayer();
    private void LateUpdate();
    public unsafe void OverrideLookTarget(Vector3 targetPosition, int priority, bool rotateBody = false);
    public void BlockLookTargetOverrides();
    private void LookForward();
    private void LerpTargetTransform(bool lookForward);
    private bool CanLookAt(Vector3 position);
    public void OverrideIKWeight(float weight);
    public void ResetIKWeight();
    private void UpdateIKWeightStrength(bool hasTarget);
}