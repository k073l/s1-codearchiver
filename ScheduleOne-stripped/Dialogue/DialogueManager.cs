using System;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.DevUtilities;
using ScheduleOne.Economy;
using ScheduleOne.Localization;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Dialogue;
public class DialogueManager : Singleton<DialogueManager>
{
    [Serializable]
    private struct CommonDialoguePresetReference
    {
        public ECommonDialoguePreset Preset;
        public LocalizedStringTable Table;
        public CommonDialoguePresetReference(ECommonDialoguePreset preset, LocalizedStringTable table);
    }

    [Serializable]
    private struct DefaultArchetypeDialogueReference
    {
        public EDialogueTableArchetype Archetype;
        public LocalizedStringTable Table;
    }

    [SerializeField]
    private CommonDialoguePresetReference[] _commonDialoguePresets;
    [SerializeField]
    private Conversation _genericConversation;
    [SerializeField]
    private DefaultArchetypeDialogueReference[] _fallbackDialogueTables;
    [SerializeField]
    private EnumLocalizedStringReferencer<ECustomerOptionUnavailableReason> _customerOptionUnavailableReasons;
    [SerializeField]
    private EnumLocalizedStringReferencer<EPlayerDialogueLine> _playerDialogueLines;
    private RuntimeDialogueCollection _fallbackDialogue;
    public Conversation GenericConversation => _genericConversation;
    public RuntimeDialogueCollection FallbackDialogue => _fallbackDialogue;

    protected override void Awake();
    private void BuildFallbackDialogue();
    public LocalizedStringTable GetCommonDialoguePresetTable(ECommonDialoguePreset preset);
    public string GetCustomerOptionUnavailableString(ECustomerOptionUnavailableReason reason);
    public string GetPlayerDialogueLineString(EPlayerDialogueLine line);
    private LocalizedStringTable GetDefaultArchetypeDialogueTable(EDialogueTableArchetype archetype);
}