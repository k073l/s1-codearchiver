using System.Collections.Generic;
using ScheduleOne.ItemFramework;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ScheduleOne;
public static class ItemUtility
{
    public static readonly Color32 QuantityTextColor;
    private static readonly List<string> QuantityAfterItemNameLocales;
    public static string FormatQuantity(int quantity, bool applyColor = false);
    public static string FormatQuantity(int quantity, string itemName, bool applyColor = false);
    public static string FormatQuantity(int quantity, ItemDefinition itemDefinition, bool applyColor = false);
    public static string FormatQuantity(int quantity, ItemDefinition itemDefinition, EQuality quality, bool applyColor = false);
    private static bool IsQuantityAfterItemNameLocale();
}