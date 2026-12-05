using System;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace ScheduleOne.Law;
[Serializable]
public class Crime
{
    public virtual string CrimeName { get; protected set; } = "Crime";
    public virtual string CrimeId => null;

    public virtual string GetLocalizedName(TableReference crimesTable);
}