using ScheduleOne.DevUtilities;
using ScheduleOne.ItemFramework;
using ScheduleOne.NPCs;
using UnityEngine;

namespace ScheduleOne.Economy;
public static class StandardsMethod
{
    public static string GetName(this ECustomerStandard property);
    public static EQuality GetCorrespondingQuality(this ECustomerStandard property);
}