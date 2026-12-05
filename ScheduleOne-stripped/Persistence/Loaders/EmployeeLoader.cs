using System;
using ScheduleOne.DevUtilities;
using ScheduleOne.Employees;
using ScheduleOne.Persistence.Datas;
using ScheduleOne.Property;
using UnityEngine;

namespace ScheduleOne.Persistence.Loaders;
public class EmployeeLoader : NPCLoader
{
    public override string NPCType => typeof(EmployeeData).Name;

    protected virtual Employee CreateAndLoadEmployee(DynamicSaveData saveData);
}