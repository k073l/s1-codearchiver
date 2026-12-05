using System;

namespace ScheduleOne.Law;
[Serializable]
public class AttemptingToSell : Crime
{
    public override string CrimeName { get; protected set; } = "Attempting to sell illicit items";
    public override string CrimeId => "attempting_to_sell";
}