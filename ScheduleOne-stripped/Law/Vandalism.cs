using System;

namespace ScheduleOne.Law;
[Serializable]
public class Vandalism : Crime
{
    public override string CrimeName { get; protected set; } = "Vandalism";
    public override string CrimeId => "vandalism";
}