using System;

namespace ScheduleOne.Dialogue;
public readonly struct DialogueTableValidationResult
{
    public EDialogueTableArchetype Archetype { get; }
    public string[] MissingKeys { get; }
    public string[] PresentKeys { get; }
    public string[] UnexpectedKeys { get; }
    public bool IsComplete => MissingKeys.Length == 0;
    public int RequiredKeyCount => MissingKeys.Length + PresentKeys.Length;

    public DialogueTableValidationResult(EDialogueTableArchetype archetype, string[] missingKeys, string[] presentKeys, string[] unexpectedKeys);
}