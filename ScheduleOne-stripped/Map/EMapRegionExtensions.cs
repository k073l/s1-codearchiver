using ScheduleOne.DevUtilities;
using UnityEngine;

namespace ScheduleOne.Map;
public static class EMapRegionExtensions
{
    public static string GetName(this EMapRegion region);
    public static MapRegionData GetData(this EMapRegion region);
}