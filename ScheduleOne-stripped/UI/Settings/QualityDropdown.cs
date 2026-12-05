using System;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ScheduleOne.UI.Settings;
public class QualityDropdown : SettingsDropdown
{
    [SerializeField]
    private EnumLocalizedStringReferencer<GraphicsSettings.EGraphicsQuality> _qualityLocalized;
    protected override void Awake();
    private void OnDestroy();
    protected override void Start();
    protected override void OnValueChanged(int value);
    private void RegenerateOptions(Locale locale = null);
}