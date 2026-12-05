using System;

namespace ScheduleOne.Law;
[Serializable]
public class PossessingModerateSeverityDrug : Crime
{
    public override string CrimeName { get; protected set; } = "Possession of moderate-severity drug";
    public override string CrimeId => "possessing_moderate_severity_drug";
}