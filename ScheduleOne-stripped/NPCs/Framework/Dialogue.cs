using System;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Dialogue;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace ScheduleOne.NPCs.Framework;
[Serializable]
public class Dialogue
{
    public enum ECommonDialogueMode
    {
        Preset,
        Custom
    }

    [Header("Common Dialogue")]
    public ECommonDialogueMode CommonDialogueMode;
    public ECommonDialoguePreset PresetCommonDialogue;
    public LocalizedStringTable CustomCommonDialogueTable;
    [Header("Additional Dialogue")]
    public LocalizedStringTable[] AdditionalDialogueTables;
    public Dialogue GetCopy();
    public LocalizedStringTable GetCommonDialogueTable();
    public bool IsCommonDialogueTableValid();
    public List<LocalizedStringTable> GetAllDialogueTables();
}