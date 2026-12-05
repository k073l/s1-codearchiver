using ScheduleOne.Audio;
using ScheduleOne.Core;
using ScheduleOne.DevUtilities;
using ScheduleOne.Gamepad;
using ScheduleOne.PlayerScripts;
using UnityEngine;

namespace ScheduleOne.Growing;
public class GrowingMushroom : MonoBehaviour, IGamepadPointerLure
{
    private const float CapExpansionThreshold;
    [HideInInspector]
    public float LateralScaleMultiplier;
    [HideInInspector]
    public float VerticalScaleMultiplier;
    [HideInInspector]
    public float MaxCapExpansion;
    [SerializeField]
    private Transform _modelContainer;
    [SerializeField]
    private SkinnedMeshRenderer[] _meshRenderers;
    [SerializeField]
    private AudioSourceController _harvestSound;
    [Header("Clickable: Gamepad")]
    [SerializeField]
    protected GamepadPointerLureData _gamepadLure;
    [SerializeField]
    protected Transform _gamepadLureLocationOverride;
    private ShroomColony _parentColony;
    private int _alignmentIndex;
    protected bool _isLureActive;
    public IGamepadPointerLure GamepadLure => this;
    public virtual bool RegisterDefaultLureWhenEmpty => true;

    GamepadPointerLureData IGamepadPointerLure.Data => _gamepadLure;

    bool IGamepadPointerLure.IsActive { get; }

    Vector3 IGamepadPointerLure.Position { get; }

    Vector3 IGamepadPointerLure.Offset => LurePositionOffset;
    protected virtual Vector3 LurePositionOffset { get; set; }

    private void Awake();
    private void Start();
    public void Initialize(ShroomColony parentColony, int alignmentIndex);
    public void SetGrowthPercent(float percent);
    [Button]
    public void Harvest();
    protected virtual void OnDestroy();
    public void SetupLure();
    void IGamepadPointerLure.SetActive(bool value);
}