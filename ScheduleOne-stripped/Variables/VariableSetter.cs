using System;
using ScheduleOne.DevUtilities;
using UnityEngine;

namespace ScheduleOne.Variables;
[Serializable]
public class VariableSetter
{
    public string VariableName;
    public string NewValue;
    public void Execute();
    public bool Validate();
}