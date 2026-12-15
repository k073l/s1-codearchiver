using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.PlayerScripts;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ScheduleOne.Lighting;
[DefaultExecutionOrder(32000)]
public class ShadowCasterCuller : MonoBehaviour
{
    [BurstCompile]
    private struct CompactChangesJob : IJob
    {
        [ReadOnly]
        public NativeArray<byte> Changes;
        public int Count;
        [WriteOnly]
        public NativeArray<int> ChangedIndices;
        [WriteOnly]
        public NativeArray<int> ChangedCount;
        public void Execute();
    }

    [BurstCompile( /*Could not decode attribute arguments.*/)]
    private struct ShadowVisibilityJob : IJobParallelFor
    {
        [ReadOnly]
        public NativeArray<float3> Centers;
        [ReadOnly]
        public NativeArray<float3> Extents;
        [ReadOnly]
        public NativeArray<float4> Planes;
        public float3 LightDirection;
        public float LengthPerHeight;
        public float MaxShadowLength;
        public float LowestGroundHeight;
        public int DisableDelayFrames;
        public NativeArray<int> HiddenFrames;
        public NativeArray<byte> Casting;
        [WriteOnly]
        public NativeArray<byte> Changes;
        public void Execute(int i);
        private bool IsShadowVisible(int i);
    }

    private const int VisibilityBatchSize;
    private const byte ChangeNone;
    private const byte ChangeEnable;
    private const byte ChangeDisable;
    [Header("Debug")]
    [SerializeField]
    private bool _showStats;
    [Header("Static casters")]
    [SerializeField]
    private bool _staticCullingEnabled;
    [Tooltip("These transforms will be searched when baking static casters.")]
    [SerializeField]
    private Transform[] _staticCasterSearchRoots;
    [Tooltip("Static casters are only re-tested when the camera moves more than this (m) since the last test.")]
    [SerializeField]
    private float _staticMoveThreshold;
    [Tooltip("...or rotates more than this (degrees), or the sun moves more than this.")]
    [SerializeField]
    private float _staticAngleThreshold;
    [Header("Shadow volume")]
    [Tooltip("Lowest height shadows can land on (e.g. the lowest street level). Shadow length is measured from each caster's top down to this height.")]
    [SerializeField]
    private float _lowestGroundHeight;
    [Tooltip("Longest shadow considered, in metres. Caps very long shadows at low sun angles.")]
    [SerializeField]
    private float _maxShadowLength;
    [Tooltip("Extra margin (m) around the view. Covers cascade blending, soft shadow filtering and small camera movements.")]
    [SerializeField]
    private float _frustumMargin;
    [Header("Behaviour")]
    [Tooltip("Frames a caster's shadow must be out of view before its shadows are turned off. Turning back on is immediate.")]
    [SerializeField]
    private int _disableDelayFrames;
    [Header("Baked data")]
    [SerializeField]
    private Renderer[] _bakedRenderers;
    [SerializeField]
    [HideInInspector]
    private Vector3[] _bakedCenters;
    [SerializeField]
    [HideInInspector]
    private Vector3[] _bakedExtents;
    [SerializeField]
    [HideInInspector]
    private ShadowCastingMode[] _bakedShadowModes;
    private int _casterCount;
    private NativeArray<float3> _centers;
    private NativeArray<float3> _extents;
    private NativeArray<int> _hiddenFrames;
    private NativeArray<byte> _casting;
    private NativeArray<byte> _changes;
    private NativeArray<int> _changedIndices;
    private NativeArray<int> _changedCount;
    private int _culledCount;
    private NativeArray<float4> _planes;
    private readonly Plane[] _frustumPlanes;
    private JobHandle _pendingHandle;
    private bool _staticPending;
    private bool _staticCullingApplied;
    private bool _staticTestValid;
    private Vector3 _lastStaticCameraPosition;
    private Quaternion _lastStaticCameraRotation;
    private float _lastStaticFieldOfView;
    private Vector3 _lastStaticSunDirection;
    public static ShadowCasterCuller Instance { get; private set; }
    public int StaticCount => _casterCount;
    public int StaticCulledCount => _culledCount;
    public bool StaticCullingEnabled { get; set; }

    private void Awake();
    private void OnEnable();
    private void OnDisable();
    private void OnDestroy();
    private void AllocateCasterData();
    private void LateUpdate();
    private void OnBeginContextRendering(ScriptableRenderContext context, List<Camera> cameras);
    private void CompletePendingJobs(bool apply);
    private void ApplyChanges();
    private void SyncCullingState();
    private Light GetShadowLight();
    private bool StaticTestNeeded(Camera cam, Vector3 sunDirection);
    private void RememberStaticTest(Camera cam, Vector3 sunDirection);
    private JobHandle ScheduleVisibility(float3 sunDirection, float lengthPerHeight);
    private void UpdatePlanes(Camera cam);
    private float GetShadowDistance(Camera cam);
    public void RestoreAll();
    private void OnGUI();
}