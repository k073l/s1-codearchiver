using System;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ScheduleOne.Localization;
public static class LocalizationUtility
{
    private static readonly Dictionary<string, string> XboxLocaleMap;
    private static readonly Dictionary<string, string> SteamLocaleMap;
    public static Locale SourceLocale => LocalizationSettings.AvailableLocales.GetLocale(LocaleIdentifier.op_Implicit("en"));

    public static Locale[] GetSortedAvailableLocales();
    public static Locale GetLocaleByID(string code);
    public static Locale GetUserDefaultLocale();
}