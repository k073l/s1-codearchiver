using System;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.DevUtilities;
using ScheduleOne.Management.UI;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Tools;
using ScheduleOne.UI.Management;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.Management;
public class ManagementInterface : Singleton<ManagementInterface>
{
    [Serializable]
    public class ConfigurableTypePanel
    {
        public EConfigurableType Type;
        public ConfigPanel Panel;
    }

    [Header("References")]
    public Canvas Canvas;
    public TextMeshProUGUI NothingSelectedLabel;
    public TextMeshProUGUI DifferentTypesSelectedLabel;
    public RectTransform PanelContainer;
    public ClipboardScreen MainScreen;
    public ItemSelector ItemSelectorScreen;
    public ObjectSelector ObjectSelector;
    public RecipeSelector RecipeSelectorScreen;
    public TransitEntitySelector TransitEntitySelector;
    public StringSetter StringSetterScreen;
    public Button RenameButton;
    [Header("Screen")]
    public UIScreen UIScreen;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _renameLocalized;
    [SerializeField]
    protected ConfigurableTypePanel[] ConfigPanelPrefabs;
    public List<IConfigurable> Configurables;
    private bool areConfigurablesUniform;
    private ConfigPanel loadedPanel;
    private int _lastSelectableIndex;
    public ManagementClipboard_Equippable EquippedClipboard { get; protected set; }

    protected override void Awake();
    public void Open(List<IConfigurable> configurables, ManagementClipboard_Equippable _equippedClipboard);
    public void Close(bool preserveState = false);
    private void UpdateMainLabels();
    private void InitializeConfigPanel();
    private void DestroyConfigPanel();
    public ConfigPanel GetConfigPanelPrefab(EConfigurableType type);
    public void RenameButtonClicked();
}