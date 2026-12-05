using System;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.PlayerTasks;
[Serializable]
public class TaskInstruction
{
    [SerializeField]
    private string _instructionId;
    [SerializeField]
    private LocalizedString _instructionText;
    public string InstructionId => _instructionId;

    public string GetInstructionText();
    public bool HasInstructionText();
}