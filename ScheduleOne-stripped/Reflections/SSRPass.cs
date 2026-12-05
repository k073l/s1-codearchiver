using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ScheduleOne.Reflections;
public class SSRPass : ScriptableRenderPass
{
    private static class ShaderIDs
    {
        public static readonly int MinSmoothness;
        public static readonly int MaxSteps;
        public static readonly int Stride;
        public static readonly int MaxDistance;
        public static readonly int RefinementSteps;
        public static readonly int Thickness;
        public static readonly int TraceSize;
        public static readonly int BlurOffset;
        public static readonly int MaxRoughnessBlurScale;
        public static readonly int SSRIntensity;
        public static readonly int EnvironmentReplacement;
        public static readonly int SSRTexture;
    }

    private const int PassRaymarch;
    private const int PassBlurH;
    private const int PassBlurV;
    private const int PassComposite;
    private readonly SSRFeature.SSRSettings _settings;
    private readonly Material _material;
    private readonly ProfilingSampler _profilingSampler;
    private RTHandle _sourceHandle;
    private RTHandle _ssrResultHandle;
    private RTHandle _blurResultHandle;
    private RTHandle _compositeHandle;
    private Vector4 _traceSize;
    public SSRPass(SSRFeature.SSRSettings settings);
    public void SetTarget(RTHandle colorHandle);
    public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData);
    public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData);
    public void Dispose();
}