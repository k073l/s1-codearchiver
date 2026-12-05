using System;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Platform;
using ScheduleOne.UI.MainMenu;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ScheduleOne.UI.Settings;
public class DisplayModeDropdown : SettingsDropdown
{
    [SerializeField]
    private EnumLocalizedStringReferencer<DisplaySettings.EDisplayMode> _displayModeLocalized;
    private DisplaySettings.EDisplayMode[] displayModes => HardwarePlatformUtility.GetAvailableDisplayModes();

    protected override void Awake();
    protected virtual void OnEnable();
    protected virtual void OnDisable();
    protected override void OnValueChanged(int value);
    private void OnLocaleChanged(Locale locale);
    private void RegenerateOptions();
}