using System.Runtime.InteropServices;
using ScheduleOne.DevUtilities;
using Steamworks;
using UnityEngine.InputSystem;

namespace ScheduleOne.Platform;
public static class HardwarePlatformUtility
{
    private static readonly string[] ROGAllyXModelNames;
    private static readonly string[] ROGAllyModelNames;
    [DllImport("HandheldHelper")]
    private static extern bool IsDeviceHandheld();
    public static EHardwarePlatform GetCurrentPlatform();
    public static bool IsAnyGamepadConnected();
    public static DisplaySettings.EDisplayMode[] GetAvailableDisplayModes();
}