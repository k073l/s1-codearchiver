using System;
using ScheduleOne.VoiceOver;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Dialogue;
[Serializable]
public class DialogueNodeData
{
    public string Guid;
    public string DialogueText;
    public string DialogueNodeLabel;
    public Vector2 Position;
    public DialogueChoiceData[] choices;
    public EVOLineType VoiceLine;
    public LocalizedString LocalizedText;
    public DialogueNodeData GetCopy();
    public string GetDisplayText();
}