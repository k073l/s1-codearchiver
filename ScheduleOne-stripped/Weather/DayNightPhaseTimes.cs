using System;
using UnityEngine;

namespace ScheduleOne.Weather;
[Serializable]
public struct DayNightPhaseTimes
{
    public float MinDawnHour;
    public float SunRiseHour;
    public float MaxDawnHour;
    public float MinDuskHour;
    public float SunSetHour;
    public float MaxDuskHour;
    public float SunRiseAngle;
    public float SunSetAngle;
    public float MoonRiseAngle;
    public float MoonSetAngle;
    public float GetSunLightAngle(float timePercentage);
    public float GetMoonAngle(float timePercentage);
}