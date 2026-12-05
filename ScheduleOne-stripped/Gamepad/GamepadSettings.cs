using System;
using UnityEngine;

namespace ScheduleOne.Gamepad;
[Serializable]
public class GamepadSettings
{
    private const float MinCameraSensitivity;
    private const float MaxCameraSensitivity;
    private const float MinPointerSensitivity;
    private const float MaxPointerSensitivity;
    public float GamepadCameraSensitivity;
    public float PointerSensitivity;
    public static float NormalizeCameraSensitivity(float sensitivity);
    public static float DenormalizeCameraSensitivity(float normalizedSensitivity);
    public static float NormalizePointerSensitivity(float sensitivity);
    public static float DenormalizePointerSensitivity(float normalizedSensitivity);
}