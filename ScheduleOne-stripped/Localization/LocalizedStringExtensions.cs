using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace ScheduleOne.Localization;
public static class LocalizedStringExtensions
{
    public static bool Validate(this LocalizedString localizedString, Object context = null);
    public static string ApplyReplacement(this LocalizedString localizedString, string placeholder, string replacementValue);
    public static string ApplyReplacements(this LocalizedString localizedString, List<Tuple<string, string>> replacementValues);
}