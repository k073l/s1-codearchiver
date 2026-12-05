using System;
using UnityEngine;

namespace ScheduleOne.DevUtilities;
[Serializable]
public class InputSettings
{
    public enum EActionMode
    {
        Press,
        Hold
    }

    private const float MinCameraSensitivity;
    private const float MaxCameraSensitivity;
    public float MouseSensitivity;
    public bool InvertMouse;
    public EActionMode SprintMode;
    public string BindingOverrides;
    public static float NormalizeCameraSensitivity(float sensitivity);
    public static float DenormalizeCameraSensitivity(float normalizedSensitivity);
}