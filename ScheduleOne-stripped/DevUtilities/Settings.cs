using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using ScheduleOne.Audio;
using ScheduleOne.Core.Audio;
using ScheduleOne.Gamepad;
using ScheduleOne.Localization;
using ScheduleOne.Networking;
using ScheduleOne.Platform;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Preferences;
using ScheduleOne.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ScheduleOne.DevUtilities;
public class Settings : PersistentSingleton<Settings>
{
    public enum EUnitType
    {
        Metric,
        Imperial
    }

    private const float DefaultFixedTimeStep;
    private const float XboxFixedTimeStep;
    public const float MinYPos;
    public const string BETA_ARG;
    public List<string> LaunchArgs;
    private static DisplayInfo _lastAppliedDisplayInfo;
    public DisplaySettings DisplaySettings;
    public DisplaySettings UnappliedDisplaySettings;
    public GraphicsSettings GraphicsSettings;
    public AudioSettings AudioSettings;
    public InputSettings InputSettings;
    public GamepadSettings GamepadSettings;
    public OtherSettings OtherSettings;
    public InputActionAsset InputActions;
    public GameInput GameInput;
    public ScriptableRendererFeature SSAO;
    public ScriptableRendererFeature GodRays;
    [Tooltip("Global graphics settings (e.g motion blur) will be applied to these post processing profiles.")]
    [SerializeField]
    private VolumeProfile[] _mainPostProcessingProfiles;
    [Header("URP Assets")]
    [SerializeField]
    private UniversalRenderPipelineAsset[] _urpAssets;
    [Header("Platform Default Settings")]
    [SerializeField]
    private List<PlatformDefaultSettings> _platformDefaultSettingsList;
    [SerializeField]
    private PlatformDefaultSettings _fallbackDefaultSettings;
    [Header("Camera")]
    public bool InvertMouse;
    public float CameraFOV;
    public InputSettings.EActionMode SprintMode;
    [Range(0f, 1f)]
    public float CameraBobIntensity;
    [Header("Bindings")]
    [SerializeField]
    private List<InputActionReference> _gamepadRebindings;
    [SerializeField]
    private List<InputActionReference> _pcRebindings;
    [Header("Platform Settings References")]
    [SerializeField]
    private PlatformDefaultSettings _SeriesSDefaultSettings;
    [SerializeField]
    private PlatformDefaultSettings _SeriesXDefaultSettings;
    private InputActionMap playerControls;
    public Action onInputsApplied;
    public Action onUnappliedDisplayIndexChanged;
    private float mouseCameraSensitivity;
    private float gamepadCameraSensitivity;
    private string _defaultBindingOverrides;
    private bool _platformDefaultSettingsReady;
    private MotionBlur[] _motionBlurEffects;
    public static bool ChristmasEventActive { get; private set; }
    public bool PausingFreezesTime { get; }
    public EUnitType UnitType { get; private set; }
    public float LookSensitivity { get; }
    public List<InputActionReference> GamepadRebindings => _gamepadRebindings;
    public List<InputActionReference> PCRebindings => _pcRebindings;
    private PlatformDefaultSettings _currentPlatformDefaultSettings { get; }

    public event Action onDisplaySettingsApplied;
    public event Action onQualitySettingsChanged;
    protected override void Awake();
    protected override void Start();
    private void ApplyFixedTimeStep();
    private void ReadAllSettings();
    private void ApplyAllSettings();
    public void ApplyDisplaySettings(DisplaySettings settings);
    private bool CurrentPlatformSupportsMultipleDisplays();
    private void ApplyResolutionScale(float scale);
    private void MoveMainWindowTo(DisplayInfo displayInfo);
    public void ReloadGraphicsSettings();
    public void ApplyGraphicsSettings(GraphicsSettings settings);
    private GraphicsSettings ImplementHardcodedGraphicsSettings(GraphicsSettings originalSettings);
    private DisplaySettings ImplementHardcodedDisplaySettings(DisplaySettings originalSettings);
    public void ReloadAudioSettings();
    public void ApplyAudioSettings(AudioSettings settings);
    public void ReloadInputSettings();
    public void ApplyInputSettings(InputSettings settings);
    public void ReloadOtherSettings();
    public void ApplyOtherSettings(OtherSettings settings);
    public void ReloadGamepadSettings();
    public void ApplyGamepadSettings(GamepadSettings settings);
    public void RestoreDefaultKeyboardBindings();
    public void RestoreDefaultGamepadBindings();
    public void WriteDisplaySettings(DisplaySettings settings);
    public DisplaySettings ReadDisplaySettings();
    private int GetDefaultResolutionIndex();
    public void WriteGraphicsSettings(GraphicsSettings settings);
    public GraphicsSettings ReadGraphicsSettings();
    public void WriteAudioSettings(AudioSettings settings);
    public AudioSettings ReadAudioSettings();
    public void WriteGamepadSettings(GamepadSettings settings);
    public GamepadSettings ReadGamepadSettings();
    public void WriteInputSettings(InputSettings settings);
    public InputSettings ReadInputSettings();
    public void WriteOtherSettings(OtherSettings settings);
    public OtherSettings ReadOtherSettings();
    public string GetActionControlPath(string actionName);
    private EUnitType GetDefaultUnitTypeForPlayer();
}