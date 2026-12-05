using System;

namespace ScheduleOne.Law;
[Serializable]
public class FailureToComply : Crime
{
    public override string CrimeName { get; protected set; } = "Failure to comply with police instruction";
    public override string CrimeId => "failure_to_comply";
}