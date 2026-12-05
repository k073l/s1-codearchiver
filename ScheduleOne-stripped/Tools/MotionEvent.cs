using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScheduleOne.Tools;
public class MotionEvent
{
    public const int SpreadFrames;
    public const int MinActionsPerFrame;
    public List<Action> Actions;
    public Vector3 LastUpdatedDistance;
    private int _cursor;
    private int _remaining;
    public bool IsPending => _remaining > 0;

    public void Update(Vector3 newPosition);
    public void Trigger(Vector3 newPosition);
    public int ProcessPending();
    public int ProcessPending(int maxActions);
}