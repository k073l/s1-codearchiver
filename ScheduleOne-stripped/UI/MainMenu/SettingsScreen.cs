using System;
using System.Collections;
using FishNet;
using ScheduleOne.DevUtilities;
using ScheduleOne.Persistence;
using ScheduleOne.UI.Settings;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI.MainMenu;
public class SettingsScreen : MenuScreen
{
    [Serializable]
    public class SettingsCategory
    {
        public Toggle Toggle;
        public GameObject Panel;
    }

    public SettingsCategory[] Categories;
    public Button ApplyDisplayButton;
    public ConfirmDisplaySettings ConfirmDisplaySettings;
    public GameObject ActiveDisplaySelection;
    public GameObject[] HostOnlyGameObjects;
    public UITab Tab;
    [SerializeField]
    private LocalizedString _pressKeyLocalized;
    [SerializeField]
    private GameObject[] _enabledOnlyInMainMenu;
    private bool _initialized;
    public string PressKeyLocalized => _pressKeyLocalized.GetLocalizedString();

    private void OnEnable();
    protected override void Awake();
    protected override void OnOpen();
    public void ShowCategory(int index);
    public void ApplyDisplaySettings(bool showRevertMenu);
}