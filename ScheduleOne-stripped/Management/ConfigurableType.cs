using ScheduleOne.DevUtilities;
using UnityEngine.Localization;

namespace ScheduleOne.Management;
public static class ConfigurableType
{
    public static string GetName(this EConfigurableType type);
    public static LocalizedString GetLocalizedString(this EConfigurableType type);
}