using System;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.UI.MainMenu;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ScheduleOne.UI.Settings;
public class LanguageDropdown : SettingsDropdown
{
    private Locale[] options;
    protected override void Awake();
    protected override void OnValueChanged(int value);
}