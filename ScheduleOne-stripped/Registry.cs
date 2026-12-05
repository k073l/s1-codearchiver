using System;
using System.Collections.Generic;
using ScheduleOne.Core.Items.Framework;
using ScheduleOne.DevUtilities;
using ScheduleOne.ItemFramework;
using ScheduleOne.Localization;
using ScheduleOne.Persistence;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace ScheduleOne;
public class Registry : PersistentSingleton<Registry>
{
    [Serializable]
    public class ItemRegister
    {
        [HideInInspector]
        public string name;
        public string ID;
        public ItemDefinition Definition;
    }

    [SerializeField]
    private LocalizedStringTable _itemCategoryNames;
    [SerializeField]
    private LocalizedStringTable _itemLegalStatusNames;
    [SerializeField]
    private List<ItemRegister> ItemRegistry;
    [SerializeField]
    private EnumLocalizedStringReferencer<EQuality> _qualityNames;
    private List<ItemRegister> _itemsAddedAtRuntime;
    private Dictionary<int, ItemRegister> _itemDictionary;
    private Dictionary<string, string> itemIDAliases;
    private static Dictionary<EItemCategory, LocalizedString> _itemCategoryLocalizedStrings;
    private static Dictionary<ELegalStatus, LocalizedString> _itemLegalStatusLocalizedStrings;
    private void OnValidate();
    protected override void Awake();
    private void GetLocalizedStrings();
    public static ItemDefinition GetItem(string ID);
    public static bool ItemExists(string ID);
    public static T GetItem<T>(string ID)
        where T : ItemDefinition;
    public ItemDefinition _GetItem(string ID, bool warnIfNonExistent = true);
    private static int GetHash(string ID);
    private static string RemoveAssetsAndPrefab(string originalString);
    protected override void Start();
    public void AddToRegistry(ItemDefinition item);
    public List<ItemDefinition> GetAllItems();
    private void AddToItemDictionary(ItemRegister reg);
    private void RemoveItemFromDictionary(ItemRegister reg);
    public void RemoveRuntimeItems();
    public void RemoveFromRegistry(ItemDefinition item);
    public static string GetLocalizedCategoryName(EItemCategory category);
    public static string GetLocalizedLegalStatusName(ELegalStatus status);
    public string GetLocalizedQualityName(EQuality quality);
}