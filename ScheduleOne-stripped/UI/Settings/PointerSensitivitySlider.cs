using ScheduleOne.DevUtilities;
using ScheduleOne.Gamepad;
using UnityEngine;

namespace ScheduleOne.UI.Settings;
public class PointerSensitivitySlider : SettingsSlider
{
    protected virtual void Start();
    protected override void OnValueChanged(float value);
    private float GetSliderValue();
}