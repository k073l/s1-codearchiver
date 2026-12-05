using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.UI.Settings;
public class MotionBlurSlider : SettingsSlider
{
    [SerializeField]
    private LocalizedString _offLocalized;
    protected virtual void Start();
    protected override void OnValueChanged(float value);
    protected override string GetDisplayValue(float value);
}