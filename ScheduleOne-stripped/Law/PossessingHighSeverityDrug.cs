using System;

namespace ScheduleOne.Law;
[Serializable]
public class PossessingHighSeverityDrug : Crime
{
    public override string CrimeName { get; protected set; } = "Possession of high-severity drug";
    public override string CrimeId => "possessing_high_severity_drug";
}