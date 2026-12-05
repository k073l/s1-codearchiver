using System;

namespace ScheduleOne.Law;
[Serializable]
public class PossessingControlledSubstances : Crime
{
    public override string CrimeName { get; protected set; } = "Possession of controlled substances";
    public override string CrimeId => "possessing_controlled_substances";
}