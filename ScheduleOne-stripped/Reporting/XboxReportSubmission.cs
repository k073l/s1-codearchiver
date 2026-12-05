using System;
using System.Collections.Generic;

namespace ScheduleOne.Reporting;
[Serializable]
public class XboxReportSubmission
{
    public string auth;
    public string userId;
    public string title;
    public string description;
    public ReportTag[] tags;
    public Dictionary<string, string> metadata;
}