using System;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Dialogue;
[Serializable]
public class DialogueChoiceData
{
    public string Guid;
    public string ChoiceText;
    public string ChoiceLabel;
    public bool ShowWorldspaceDialogue;
    public LocalizedString LocalizedChoiceText;
    public DialogueChoiceData(string text, string choiceLabel, bool autoGenerateGuid = true);
    public DialogueChoiceData();
    public DialogueChoiceData GetCopy();
    public string GetDisplayText();
}