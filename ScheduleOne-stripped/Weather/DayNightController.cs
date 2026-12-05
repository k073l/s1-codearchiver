using ScheduleOne.Core;
using ScheduleOne.Core.Utilities;
using ScheduleOne.Core.Weather;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using UnityEngine;

namespace ScheduleOne.Weather;
public class DayNightController : MonoBehaviour
{
    [Header("Components")]
    [SerializeField]
    private GameObject _lightPivot;
    [SerializeField]
    private MeshRenderer _skyRenderer;
    [Header("Lights")]
    [SerializeField]
    private Transform _skyLightPivot;
    [SerializeField]
    private Light _sunLight;
    [SerializeField]
    private Light _moonLight;
    [SerializeField]
    private Light _ambientLight;
    [SerializeField]
    private AnimationCurve _fadeInCurve;
    [SerializeField]
    private AnimationCurve _fadeOutCurve;
    [Header("Settings")]
    [SerializeField]
    private DayNightPhaseTimes _dayNightPhaseTimes;
    [Header("Debugging & Development")]
    [SerializeField]
    private float _debugRotationSpeed;
    [SerializeField]
    private float _debugTimeSpeed;
    [SerializeField]
    private bool _enableDebugTimeControl;
    [SerializeField]
    private bool _debugAutoUpdateTime;
    [SerializeField]
    [Range(0f, 24f)]
    private float _timeInHours;
    private float _timePercentage;
    private bool _isDay;
    private Quaternion _currentSunLightRotation;
    private Quaternion _currentMoonLightRotation;
    private Quaternion _targetSunDiskRotation;
    private Quaternion _targetMoonDiskRotation;
    private Quaternion _currentSunDiskRotation;
    private Quaternion _currentMoonDiskRotation;
    private const float SUN_SHADOW_STRENGTH;
    private const float MOON_SHADOW_STRENGTH;
    public const float MAX_LIGHT_INTENSITY;
    private static readonly int TimeOfDayId;
    private static readonly int SunDirectionId;
    private static readonly int MoonDirectionId;
    private bool _overrideTimeOfDay;
    private int _timeOfDayOverride;
    public bool TimeOfDayOverridden { get; }

    private void Update();
    private SkyState EvaluateSky(SkyState state, SkySettings activeSettings, SkySettings neighbourSettings, float blend, float timeInTwentyFourHour, float timePercentage);
    private SkyState BlendSky(SkyState from, SkyState to, float blend);
    private void UpdateSky(SkyState skyState);
    private void SetLights(bool isDay);
    private void UpdateRotation();
    private void SnapRotation();
    private void UpdateShaderDirections();
    private void SetRotation();
    private bool IsDay(float timeInTwentyFourHour);
    public SkyState EvaluateSky(SkySettings activeSettings, SkySettings neighbourSettings, float blend, SkySettings overrideSkySettings = null, float overrideBlend = 0f);
    public float EvaluateFloatByTimeOfDay(DynamicGradient gradient);
    public Color EvaluateColorByTimeOfDay(DynamicGradient gradient);
    public void OverrideTimeOfDay(int timeOfDay);
    public void ClearTimeOfDayOverride();
    private void ApplyTimeOfDayOverride();
    public void OnUpdateTime(float normalisedTime);
    public void OnTick();
    public void OnTimeSet(float normalisedTime);
}