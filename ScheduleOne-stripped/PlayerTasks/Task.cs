using System;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Gamepad;
using ScheduleOne.PlayerScripts;
using ScheduleOne.State;
using ScheduleOne.UI;
using UnityEngine;

namespace ScheduleOne.PlayerTasks;
public abstract class Task : ScheduleOne.State.State
{
    public enum EOutcome
    {
        Cancelled,
        Success,
        Fail
    }

    private const float ClickDetectionRange;
    private const float MultiGrabForceMultiplier;
    protected float ClickDetectionRadius;
    protected float MultiGrabRadius;
    public bool ClickDetectionEnabled;
    public Action onTaskSuccess;
    public Action onTaskFail;
    public Action onTaskStop;
    protected Clickable clickable;
    protected Draggable draggable;
    protected DraggableConstraint constraint;
    protected float hitDistance;
    protected Vector3 relativeHitOffset;
    private bool multiDraggingEnabled;
    private Transform multiGrabProjectionPlane;
    private List<Draggable> multiDragTargets;
    private bool isMultiDragging;
    private List<Clickable> forcedClickables;
    protected LayerMask clickablesLayerMask;
    public abstract string TaskId { get; }
    public virtual string TaskName { get; protected set; }
    public string CurrentInstruction { get; protected set; } = string.Empty;
    public bool TaskActive { get; private set; }
    public EOutcome Outcome { get; protected set; }
    protected virtual string TaskPointerData => "Default";
    protected virtual string InputWord { get; }
    protected TaskData _taskData { get; private set; }

    public Task();
    public virtual void CancelTask();
    public virtual void StopTask();
    public virtual void Success();
    public virtual void Fail();
    public virtual void Update();
    protected virtual void UpdateCursor();
    public virtual void LateUpdate();
    private Vector3 GetMultiDragOrigin();
    public virtual void FixedUpdate();
    public void ForceStartClick(Clickable _clickable);
    public void ForceEndClick(Clickable _clickable);
    private void UpdateDraggablePhysics();
    protected virtual Clickable GetClickable(out RaycastHit hit);
    protected void EnableMultiDragging(Transform projectionPlane, float radius = 0.08f);
    protected void DisableMultiDragging();
    protected string GetInstructionText(string instructionId);
    protected string GetInstructionTextWithArguments(string instructionId, params Tuple<string, string>[] replacements);
}