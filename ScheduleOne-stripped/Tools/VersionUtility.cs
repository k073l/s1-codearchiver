using System;

namespace ScheduleOne.Tools;
public static class VersionUtility
{
    private const int COMPONENT_BITS;
    private const int MAX_COMPONENT;
    private const int MAX_MAJOR;
    public static long GetVersionNumber(int major, int minor, int patch, int build = 0);
    public static long GetVersionNumber(string version);
    public static bool TryGetVersionNumber(string version, out long result);
    private static long Pack(int major, int minor, int patch, int build);
    private static bool TryReadComponent(string version, ref int index, int max, out int value);
    private static bool IsSeparatorBeforeDigit(string version, int index, char separator);
    private static bool IsDigit(char c);
}