using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.UI.MainMenu;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ScheduleOne.UI.Settings;
public class UnitsModeDropdown : SettingsDropdown
{
    [SerializeField]
    private LocalizedString _metricLocalized;
    [SerializeField]
    private LocalizedString _imperialLocalized;
    protected override void Awake();
    private void OnDestroy();
    protected virtual void OnEnable();
    protected override void OnValueChanged(int value);
    private void RegenerateOptions(Locale newLocale = null);
}