using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace ScheduleOne.Dialogue;
public class RuntimeDialogueCollection
{
    private enum EOverrideMode
    {
        ReplaceAll,
        Append
    }

    private EOverrideMode _overrideMode;
    private Dictionary<string, List<string>> _dialogueLines;
    private RuntimeDialogueCollection _fallbackCollection;
    public RuntimeDialogueCollection(List<LocalizedStringTable> stringTables);
    public void SetFallbackCollection(RuntimeDialogueCollection fallbackCollection);
    private void AddTable(LocalizedStringTable table);
    private static string GetEntryText(TableReference tableReference, StringTable stringTable, long keyId);
    public string GetDialogueLine(string key);
    public string GetDialogueLine(string key, out int variantIndex);
    public string GetDialogueLine(string key, int variantIndex, bool fallbackToOtherVariant = true);
    public bool DoesDialogueKeyExist(string key);
    public bool TryGetDialogueLine(string key, out string line);
}