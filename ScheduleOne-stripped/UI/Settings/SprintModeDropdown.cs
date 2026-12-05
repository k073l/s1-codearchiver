using System;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ScheduleOne.UI.Settings;
public class SprintModeDropdown : SettingsDropdown
{
    [SerializeField]
    private EnumLocalizedStringReferencer<InputSettings.EActionMode> _actionModeNames;
    protected override void Awake();
    private void OnDestroy();
    protected override void Start();
    protected override void OnValueChanged(int value);
    private void OnSelectedLocaleChanged(Locale locale);
    private void GenerateOptions();
}