using UnityEngine;

namespace ScheduleOne.PlayerTasks;
[CreateAssetMenu(fileName = "NewTaskData", menuName = "ScheduleOne/Tasks/TaskData")]
public class TaskData : ScriptableObject
{
    [SerializeField]
    private string _taskId;
    [SerializeField]
    private TaskInstruction[] _instructions;
    public string TaskId => _taskId;

    public string GetInstructionText(string instructionId);
}