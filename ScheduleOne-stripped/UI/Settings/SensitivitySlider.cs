using ScheduleOne.DevUtilities;
using ScheduleOne.Gamepad;
using UnityEngine;

namespace ScheduleOne.UI.Settings;
public class SensitivitySlider : SettingsSlider
{
    public enum ESensitivityType
    {
        Mouse,
        Gamepad
    }

    [SerializeField]
    private ESensitivityType _sensitivityType;
    private float _rawSensitivity { get; set; }

    protected virtual void Start();
    protected override void OnValueChanged(float value);
    private float GetSliderValue();
}