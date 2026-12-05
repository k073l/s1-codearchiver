using System;
using System.Collections.Generic;
using FishNet;
using ScheduleOne.Core;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Persistence.Datas;
using UnityEngine;
using UnityEngine.AI;

namespace ScheduleOne.Trash;
[RequireComponent(typeof(BoxCollider))]
public class TrashGenerator : MonoBehaviour, IGUIDRegisterable
{
    public const float TRASH_GENERATION_FRACTION;
    public const float DEFAULT_TRASH_PER_M2;
    public static List<TrashGenerator> AllGenerators;
    [Range(1f, 200f)]
    [SerializeField]
    private int MaxTrashCount;
    [SerializeField]
    private int TrashCountMultiplier;
    [SerializeField]
    private List<TrashItem> generatedTrash;
    [Header("Settings")]
    public LayerMask GroundCheckMask;
    private BoxCollider boxCollider;
    public string StaticGUID;
    public Guid GUID { get; protected set; }

    public void SetGUID(Guid guid);
    private void Awake();
    private void Start();
    private void OnValidate();
    private void OnDestroy();
    private void OnDrawGizmos();
    public void AddGeneratedTrash(TrashItem item);
    public void RemoveGeneratedTrash(TrashItem item);
    [Button]
    private void RegenerateGUID();
    [Button]
    private void AutoCalculateTrashCount();
    [Button]
    private void GenerateMaxTrash();
    private void SleepStart();
    private void GenerateTrash(int count);
    public bool ShouldSave();
    public virtual TrashGeneratorData GetSaveData();
}