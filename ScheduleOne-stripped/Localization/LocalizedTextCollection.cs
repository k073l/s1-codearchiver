using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace ScheduleOne.Localization;
public class LocalizedTextCollection
{
    private List<LocalizedStringTable> _sourceLocalizedStringTables;
    private LocalizedTextCollection _fallbackCollection;
    public void AddSourceTable(LocalizedStringTable table);
    public void SetFallbackCollection(LocalizedTextCollection fallback);
    public string GetLocalizedText(string key);
    private StringTableEntry GetEntry(string key);
}