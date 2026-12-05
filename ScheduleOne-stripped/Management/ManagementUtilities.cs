using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Growing;
using ScheduleOne.ItemFramework;
using ScheduleOne.Localization;
using ScheduleOne.Persistence;
using ScheduleOne.UI;
using ScheduleOne.UI.Management;
using ScheduleOne.Variables;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Management;
public class ManagementUtilities : Singleton<ManagementUtilities>
{
    public List<SeedDefinition> Seeds;
    public List<ShroomSpawnDefinition> MushroomSpawns;
    [Header("Localization")]
    [SerializeField]
    private EnumLocalizedStringReferencer<EConfigurableType> _configurableTypeNames;
    [SerializeField]
    private EnumLocalizedStringReferencer<EManagementSelection> _selectionTypeNames;
    [SerializeField]
    private LocalizedString _loadingDockWithIndexLocalized;
    [SerializeField]
    private LocalizedString _mushroomTemperatureHint;
    [field: SerializeField]
    public Sprite StorageTypeIcon { get; private set; }

    [field: SerializeField]
    public StorageUIElement StorageUIElementPrefab { get; private set; }

    public string GetLoadingDockWithIndexLocalized(int index);
    protected override void Awake();
    public string GetLocalizedConfigurableTypeName(EConfigurableType type);
    public LocalizedString GetConfigurableTypeLocalizedString(EConfigurableType type);
    public string GetLocalizedSelectionTypeName(EManagementSelection type);
    public void ShowMushroomTemperatureHint();
}