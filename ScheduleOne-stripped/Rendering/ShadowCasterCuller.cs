using System;
using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace ScheduleOne.Rendering;
[DefaultExecutionOrder(32000)]
public class ShadowCasterCuller : MonoBehaviour
{
    private sealed class CasterSet : IDisposable
    {
        public readonly bool IsDynamic;
        public readonly List<Renderer> Renderers;
        public readonly List<ShadowCastingMode> OriginalModes;
        public readonly Dictionary<Renderer, int> Indices;
        public NativeArray<float3> Centers;
        public NativeArray<float3> Extents;
        public NativeArray<float3> LocalCenters;
        public NativeArray<float3> LocalExtents;
        public TransformAccessArray Transforms;
        public NativeArray<int> HiddenFrames;
        public NativeArray<byte> Casting;
        public NativeArray<byte> Changes;
        public NativeArray<int> ChangedIndices;
        public NativeArray<int> ChangedCount;
        public int CulledCount;
        private int _capacity;
        public int Count => Renderers.Count;

        public CasterSet(bool isDynamic, int initialCapacity);
        private void Grow(int capacity);
        private static void Resize<T>(ref NativeArray<T> array, int capacity)
            where T : struct;
        public void Add(Renderer renderer, Transform boundsTransform);
        public void RemoveAt(int index);
        public void RemoveDestroyed();
        public void Apply();
        public void RestoreAll();
        public void Dispose();
    }

    [BurstCompile( /*Could not decode attribute arguments.*/)]
    private struct DynamicBoundsJob : IJobParallelForTransform
    {
        [ReadOnly]
        public NativeArray<float3> LocalCenters;
        [ReadOnly]
        public NativeArray<float3> LocalExtents;
        [WriteOnly]
        public NativeArray<float3> Centers;
        [WriteOnly]
        public NativeArray<float3> Extents;
        public int Stride;
        public int Offset;
        public void Execute(int i, TransformAccess transform);
    }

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
    private const int BoundsBatchSize;
    private const int DestroyedSweepInterval;
    private const byte ChangeNone;
    private const byte ChangeEnable;
    private const byte ChangeDisable;
    [Header("References")]
    [Tooltip("Directional light casting the main shadows. Defaults to RenderSettings.sun.")]
    [SerializeField]
    private Light _light;
    [Tooltip("Camera to cull against. Defaults to Camera.main.")]
    [SerializeField]
    private Camera _camera;
    [Header("Static casters")]
    [SerializeField]
    private bool _staticCullingEnabled;
    [Tooltip("Static shadow casters baked in the editor (context menu: Bake Static Shadow Casters).")]
    [SerializeField]
    private Renderer[] _bakedRenderers;
    [Tooltip("Also register every static-batched renderer in the loaded scenes at startup.")]
    [SerializeField]
    private bool _registerStaticBatchedAtStart;
    [Tooltip("Static casters are only re-tested when the camera moves more than this (m) since the last test.")]
    [SerializeField]
    private float _staticMoveThreshold;
    [Tooltip("...or rotates more than this (degrees), or the sun moves more than this.")]
    [SerializeField]
    private float _staticAngleThreshold;
    [Header("Dynamic casters")]
    [SerializeField]
    private bool _dynamicCullingEnabled;
    [Tooltip("Register every other shadow-casting renderer in the loaded scenes at startup.")]
    [SerializeField]
    private bool _registerDynamicAtStart;
    [Tooltip("Register shadow-casting renderers in scenes loaded later.")]
    [SerializeField]
    private bool _registerDynamicOnSceneLoad;
    [Tooltip("Only renderers on these layers are registered as dynamic casters.")]
    [SerializeField]
    private LayerMask _dynamicLayers;
    [SerializeField]
    private bool _includeSkinnedMeshes;
    [Tooltip("Also register renderers on inactive GameObjects when scanning. Off keeps the dynamic set small; objects activated later are picked up by ShadowCasterCullerTarget or a rescan.")]
    [SerializeField]
    private bool _includeInactiveDynamic;
    [Tooltip("Dynamic bounds are refreshed for 1 in N casters each frame (round robin). 1 = every caster every frame. Higher is cheaper; moving objects' bounds lag by up to N frames, which the frustum margin covers.")]
    [SerializeField]
    [Range(1f, 16f)]
    private int _dynamicUpdateStride;
    [Tooltip("Rescan the loaded scenes for new dynamic casters every this many seconds. 0 = off. Each rescan searches every renderer, so prefer ShadowCasterCullerTarget on spawned prefabs.")]
    [SerializeField]
    private float _dynamicRescanInterval;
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
    [Tooltip("Shadow distance used to cut off the view. 0 = read it from the active URP asset.")]
    [SerializeField]
    private float _shadowDistanceOverride;
    [Header("Behaviour")]
    [Tooltip("Frames a caster's shadow must be out of view before its shadows are turned off. Turning back on is immediate.")]
    [SerializeField]
    private int _disableDelayFrames;
    [Header("Debug")]
    [SerializeField]
    private bool _showStats;
    private static readonly ProfilerMarker s_ScheduleMarker;
    private static readonly ProfilerMarker s_CompleteMarker;
    private static readonly ProfilerMarker s_ApplyMarker;
    private static readonly ProfilerMarker s_ScanMarker;
    private CasterSet _static;
    private CasterSet _dynamic;
    private NativeArray<float4> _planes;
    private readonly Plane[] _frustumPlanes;
    private float _nextRescanTime;
    private int _strideOffset;
    private int _framesSinceSweep;
    private JobHandle _pendingHandle;
    private bool _staticPending;
    private bool _dynamicPending;
    private bool _staticCullingApplied;
    private bool _dynamicCullingApplied;
    private bool _staticTestValid;
    private Vector3 _lastStaticCameraPosition;
    private Quaternion _lastStaticCameraRotation;
    private float _lastStaticFieldOfView;
    private Vector3 _lastStaticSunDirection;
    public static ShadowCasterCuller Instance { get; private set; }
    public int StaticCount { get; }
    public int StaticCulledCount { get; }
    public int DynamicCount { get; }
    public int DynamicCulledCount { get; }
    public bool StaticCullingEnabled { get; set; }
    public bool DynamicCullingEnabled { get; set; }
    public bool CullingEnabled { get; set; }

    private void Awake();
    private void OnEnable();
    private void Start();
    private void OnDisable();
    private void OnDestroy();
    private unsafe void OnSceneLoaded(Scene scene, LoadSceneMode mode);
    public void RegisterStatic(Renderer renderer);
    public void RegisterDynamic(Renderer renderer);
    public void RegisterHierarchy(GameObject root);
    public void Unregister(Renderer renderer);
    private bool CanRegister(Renderer renderer);
    private unsafe void ScanLoadedScenes(bool registerStaticBatched, bool registerDynamic);
    private unsafe void LateUpdate();
    private void OnBeginContextRendering(ScriptableRenderContext context, List<Camera> cameras);
    private unsafe void CompletePendingJobs(bool apply);
    private void SyncCullingState();
    private Light GetShadowLight();
    private bool StaticTestNeeded(Camera cam, Vector3 sunDirection);
    private void RememberStaticTest(Camera cam, Vector3 sunDirection);
    private JobHandle ScheduleDynamicBounds();
    private JobHandle ScheduleVisibility(CasterSet set, float3 sunDirection, float lengthPerHeight, JobHandle dependsOn);
    private void UpdatePlanes(Camera cam);
    private float GetShadowDistance(Camera cam);
    public void RestoreAll();
    private void OnGUI();
}