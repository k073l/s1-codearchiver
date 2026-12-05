using System;
using System.Collections.Generic;

namespace ScheduleOne.Reporting;
[Serializable]
public class SteamReportSubmission
{
    public string ticket;
    public string title;
    public string description;
    public ReportTag[] tags;
    public Dictionary<string, string> metadata;
}