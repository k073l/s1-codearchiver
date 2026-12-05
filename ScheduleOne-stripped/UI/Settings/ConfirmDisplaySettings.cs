using ScheduleOne.DevUtilities;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI.Settings;
public class ConfirmDisplaySettings : MonoBehaviour
{
    public const float RevertTime;
    [SerializeField]
    private Slider _revertProgressSlider;
    private float timeUntilRevert;
    private DisplaySettings oldSettings;
    private DisplaySettings newSettings;
    public bool IsOpen { get; }

    public void Awake();
    public void Open(DisplaySettings _oldSettings, DisplaySettings _newSettings);
    public void Exit(ExitAction action);
    public void Update();
    public void Close(bool revert);
}