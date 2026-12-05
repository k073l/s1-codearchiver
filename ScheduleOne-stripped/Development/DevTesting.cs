using System;
using System.Collections.Generic;
using ScheduleOne.Core;
using UnityEngine;

namespace ScheduleOne.Development;
public class DevTesting : MonoBehaviour
{
    public struct GrassInstance
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public int prototypeIndex;
    }

    [Header("Grass Instance Settings")]
    [SerializeField]
    private float radius;
    [SerializeField]
    [Range(0.001f, 1f)]
    private float keepChance;
    [SerializeField]
    private int maxInstances;
    private List<GrassInstance> _grassInstances;
    [Button]
    public void CreateGrassInstances();
    [Button]
    public void ClearGrassInstances();
    public List<GrassInstance> Extract(Terrain terrain, Vector3 centerPos, float radius, int seed = 12345);
    public void OnDrawGizmos();
}