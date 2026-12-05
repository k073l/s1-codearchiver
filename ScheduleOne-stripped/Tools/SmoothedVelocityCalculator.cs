using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace ScheduleOne.Tools;
public class SmoothedVelocityCalculator : MonoBehaviour
{
    private static readonly List<SmoothedVelocityCalculator> activeCalculators;
    private static SmoothedVelocityCalculatorUpdater updater;
    private static readonly ProfilerMarker sampleAllMarker;
    private int activeIndex;
    private bool hasStarted;
    public bool DEBUG;
    [Header("Settings")]
    [SerializeField]
    private float SampleLength;
    [SerializeField]
    private float MaxReasonableVelocity;
    [SerializeField]
    private int sampleCount;
    private RollingAverage<Vector3> velocityHistory;
    private Vector3 lastSamplePosition;
    private float timeOnLastSample;
    private float timeSinceLastSample;
    private bool isTargetValid;
    private float sampleIntervalCached;
    private float maxReasonableVelocitySqrCached;
    public Transform Target { get; private set; }
    public virtual Vector3 Velocity { get; }

    private void Awake();
    private void Start();
    private void OnEnable();
    private void OnDisable();
    private void Register();
    private void Unregister();
    internal unsafe static void SampleAll();
    private void Sample(float now);
    public void FlushBuffer();
    public void SetTarget(Transform target);
    public void SetSampleLength(float length);
    public void SetMaxReasonableVelocity(float maxVelocity);
}