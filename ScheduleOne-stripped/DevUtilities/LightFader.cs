using System;
using Unity.Profiling;
using UnityEngine;

namespace ScheduleOne.DevUtilities;
public static class LightFader
{
    internal struct FadeBand
    {
        public float FadeStartSqr;
        public float MaxDistance;
        public float MaxSqr;
        public float InvFadeRange;
        public float TrackInnerSqr;
        public float TrackOuterSqr;
    }

    private struct DistanceEntry
    {
        public Vector3 Position;
        public FadeBand Band;
        public float Fade;
        public bool Moving;
    }

    private const float MinFadeStep;
    private static readonly ProfilerMarker TickMarker;
    private static OptimizedLight[] _timed;
    private static int _timedCount;
    private static OptimizedLight[] _distanceLights;
    private static DistanceEntry[] _distanceEntries;
    private static int _distanceCount;
    public static int FadingCount => _timedCount;
    public static int DistanceTrackedCount => _distanceCount;

    [RuntimeInitializeOnLoadMethod( /*Could not decode attribute arguments.*/)]
    private static void ResetStatics();
    public unsafe static void Tick(float deltaTime, Vector3 cameraPosition);
    internal static void Add(OptimizedLight light);
    internal static void Remove(OptimizedLight light);
    private static void TickTimed(float deltaTime);
    internal static void TrackDistance(OptimizedLight light, Vector3 position, bool moving);
    internal static void RemoveDistance(OptimizedLight light);
    private static void RemoveDistanceAt(int index);
    private static void TickDistance(Vector3 cameraPosition);
}