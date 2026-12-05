using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace ScheduleOne.Dialogue;
public static class DialogueTableValidator
{
    public const char VariantSeparator;
    public const int NoVariantIndex;
    public static DialogueTableValidationResult Validate(StringTable table, EDialogueTableArchetype archetype);
    public static IReadOnlyList<string> AddMissingEntries(StringTable table, EDialogueTableArchetype archetype, string defaultValue = "");
    public static bool TrySplitVariantKey(string key, out string baseKey, out int variantIndex);
    public static string GetBaseKey(string key);
    public static string GetBaseKey(string key, out int variantIndex);
    public static string MakeVariantKey(string baseKey, int variantIndex);
    public static HashSet<string> CollectBaseKeys(StringTable table);
}