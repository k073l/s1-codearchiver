using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using UnityEngine;

namespace ScheduleOne.Economy;
public static class DealWindowExtensions
{
    public static DealWindowInfo GetInfo(this EDealWindow window);
    public static string GetName(this EDealWindow window);
}