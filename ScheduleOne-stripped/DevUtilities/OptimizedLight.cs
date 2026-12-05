using System;
using ScheduleOne.PlayerScripts;
using UnityEngine;
using UnityEngine.Serialization;

namespace ScheduleOne.DevUtilities;
[RequireComponent(typeof(Light))]
[ExecuteInEditMode]
public class OptimizedLight : MonoBehaviour
{
    public enum ECullMode
    {
        Default,
        FadeIntensity,
        FadeWithDistance
    }

    private const float FadeHysteresisSqr;
    private const float FadeSnapInsideSqr;
    private const float FadeSnapOutsideSqr;
    private const float TrackMarginMetres;
    private const float MovedSqr;
    [SerializeField]
    [FormerlySerializedAs("Enabled")]
    private bool _Enabled;
    [HideInInspector]
    [SerializeField]
    [FormerlySerializedAs("DisabledForOptimization")]
    private bool _DisabledForOptimization;
    [Range(10f, 500f)]
    public float MaxDistance;
    [Tooltip("Default: the light switches off the moment it passes MaxDistance.\nFadeIntensity: once past MaxDistance, the light's intensity fades to zero over FadeDuration, then it switches off.\nFadeWithDistance: the light's intensity follows distance, fading from FadeStartPercent of MaxDistance to zero at MaxDistance.\nIn both fade modes, set intensity through OptimizedLight.Intensity rather than on the Light.")]
    [SerializeField]
    private ECullMode _CullMode;
    [Tooltip("Seconds to fade fully in or out. FadeIntensity only.")]
    [Min(0.01f)]
    public float FadeDuration;
    [Tooltip("% of MaxDistance at which the light starts fading out; it reaches zero at MaxDistance. FadeWithDistance only.")]
    [Range(0f, 100f)]
    public float FadeStartPercent;
    public Light _Light;
    private Transform _transform;
    private bool culled;
    private float maxDistanceSquared;
    private int _moveThreshold;
    private bool _registered;
    private float _baseIntensity;
    private float _fade;
    private float _fadeTarget;
    private LightFader.FadeBand _band;
    private Vector3 _lastCoarsePosition;
    private bool _moving;
    internal int FadeIndex;
    internal int DistanceIndex;
    public bool Enabled { get; set; }
    public bool DisabledForOptimization { get; set; }
    public ECullMode CullMode { get; set; }
    public float Intensity { get; set; }
    internal LightFader.FadeBand Band => _band;
    internal Vector3 WorldPosition => _transform.position;

    public event Action OnEnabled;
    public event Action OnDisabled;
    public virtual void Awake();
    private void Start();
    private void OnValidate();
    private void OnDestroy();
    private void RecalculateRanges();
    private void ResetCull();
    private void UpdateCull();
    private void UpdateCullFadeOverTime(float sqrDistance);
    internal bool StepFade(float deltaTime);
    private void SnapFade();
    private void UpdateCullFadeWithDistance(float sqrDistance, Vector3 position);
    internal void SetDistanceFade(float fade);
    private void ApplyIntensity();
    public void SetEnabled(bool enabled);
    private void UpdateLightState();
}