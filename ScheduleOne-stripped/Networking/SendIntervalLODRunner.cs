using System;
using UnityEngine;

namespace ScheduleOne.Networking;
[AddComponentMenu("")]
public sealed class SendIntervalLODRunner : MonoBehaviour
{
    private const int InitialCapacity;
    private const float MinEvaluationInterval;
    private static SendIntervalLODRunner _instance;
    private static SendIntervalLOD[] _items;
    private static int _count;
    private static int _cursor;
    private static float _budget;
    private static bool _quitting;
    internal static void Register(SendIntervalLOD lod);
    internal static void Unregister(SendIntervalLOD lod);
    private static void CreateInstance();
    private static void OnQuitting();
    private void Update();
    private void OnDestroy();
}