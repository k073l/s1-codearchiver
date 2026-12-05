using System;
using FishNet.Component.Transforming;
using ScheduleOne.PlayerScripts;
using UnityEngine;

namespace ScheduleOne.Networking;
[DisallowMultipleComponent]
[RequireComponent(typeof(NetworkTransform))]
public class SendIntervalLOD : MonoBehaviour
{
    [Serializable]
    public struct Level
    {
        [Tooltip("Distance (meters) from the closest player camera at which this level starts.")]
        [Min(0f)]
        public float Distance;
        [Tooltip("Send every N ticks while in this level. 1 = every tick.")]
        [Range(1f, 255f)]
        public int SendInterval;
        public Level(float distance, int sendInterval);
    }

    public static float EvaluationInterval;
    [Tooltip("The level with the greatest Distance <= the closest camera distance is used. Distances below the first level use the first level. Sorted by Distance at runtime.")]
    [SerializeField]
    private Level[] _levels;
    [Tooltip("Extra distance (meters) past a level's start before switching out to that farther level. Stops the interval (and its RPC) flapping when a player stands on a boundary. Moving closer switches immediately.")]
    [Min(0f)]
    [SerializeField]
    private float _hysteresis;
    internal int RegistryIndex;
    private NetworkTransform _networkTransform;
    private Transform _transform;
    private int _currentLevel;
    [NonSerialized]
    private Level[] _runtimeLevels;
    public int CurrentLevel => _currentLevel;

    private void Awake();
    private void BuildRuntimeLevels();
    private void OnEnable();
    private void OnDisable();
    internal void Evaluate();
    private int SelectLevel(Level[] levels, int levelCount, float distance);
    private static void Sanitize(Level[] levels, bool sort);
}