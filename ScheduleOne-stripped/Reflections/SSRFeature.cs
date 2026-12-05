using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace ScheduleOne.Reflections;
public class SSRFeature : ScriptableRendererFeature
{
    [Serializable]
    public class SSRSettings
    {
        [Header("General Settings")]
        public Material Material;
        public RenderPassEvent RenderPassEvent;
        [Range(0f, 1f)]
        public float MinSmoothness;
        [Header("Ray Marching Settings")]
        [Range(8f, 256f)]
        public int MaxSteps;
        [Range(1f, 16f)]
        public float Stride;
        [Range(1f, 200f)]
        public float MaxDistance;
        [Range(0f, 8f)]
        public int RefinementSteps;
        [Range(0.001f, 0.5f)]
        public float Thickness;
        [Header("Blur Settings")]
        [Range(0.001f, 0.01f)]
        public float BlurSize;
        [Range(1f, 10f)]
        public float MaxRoughnessBlurScale;
        [Header("Composite Settings")]
        [Tooltip("Overall SSR strength. 1 = physically based.")]
        [Range(0f, 2f)]
        public float Intensity;
        [Tooltip("How much of the sky reflection to remove where SSR has a valid hit. 1 = SSR replaces the environment reflection (correct outdoors). Lower it in areas lit mainly by local reflection probes.")]
        [Range(0f, 1f)]
        public float EnvironmentReplacement;
    }

    [Header("SSR Settings")]
    [SerializeField]
    private SSRSettings settings;
    private SSRPass _ssrPass;
    public override void Create();
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData);
    public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData);
    protected override void Dispose(bool disposing);
}