using System.Collections.Generic;
using ScheduleOne.Core.Items.Framework;

namespace ScheduleOne.Law;
public sealed class PenaltyResult
{
    public readonly List<KeyValuePair<ELegalStatus, int>> Confiscations;
    public float Fine { get; internal set; }
    public float FinePaid { get; internal set; }
    public bool FinePaidInFull => FinePaid >= Fine;

    internal void AddConfiscation(ELegalStatus legalStatus, int count);
}