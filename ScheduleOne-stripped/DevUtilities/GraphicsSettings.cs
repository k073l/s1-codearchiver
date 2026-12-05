using System;
using UnityEngine;

namespace ScheduleOne.DevUtilities;
[Serializable]
public class GraphicsSettings
{
    public enum EAntiAliasingMode
    {
        Off,
        FXAA,
        SMAA
    }

    public enum EGraphicsQuality
    {
        Low,
        Medium,
        High,
        Ultra
    }

    public const float MotionBlurMultiplier;
    public const int MotionBlurMaxUserValue;
    public EGraphicsQuality GraphicsQuality;
    public EAntiAliasingMode AntiAliasingMode;
    public float FOV;
    public bool SSAO;
    public bool GodRays;
    public int MotionBlur;
    public float MotionBlurValue => Mathf.Clamp01((float)MotionBlur / 10f) * 0.6f;
}