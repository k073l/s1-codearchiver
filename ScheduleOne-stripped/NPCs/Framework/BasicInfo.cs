using System;
using UnityEngine.Localization;

namespace ScheduleOne.NPCs.Framework;
[Serializable]
public class BasicInfo
{
    public LocalizedString LocalizedFirstName;
    public LocalizedString LocalizedLastName;
    public string ID;
    public bool HasFirstName { get; }
    public bool HasLastName { get; }

    public BasicInfo GetCopy();
}