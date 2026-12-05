using System;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.Core;
using ScheduleOne.DevUtilities;
using ScheduleOne.Map;
using ScheduleOne.Storage;
using ScheduleOne.Variables;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Economy;
public class DeadDrop : MonoBehaviour, IGUIDRegisterable
{
    public static List<DeadDrop> DeadDrops;
    [Header("Settings")]
    [SerializeField]
    private string _deadDropId;
    public LocalizedString LocalizedName;
    public LocalizedString LocalizedDescription;
    public EMapRegion Region;
    [Header("References")]
    public WorldStorageEntity Storage;
    public POI PoI;
    public OptimizedLight Light;
    public string ItemCountVariable;
    [SerializeField]
    protected string BakedGUID;
    [Header("Obsolete")]
    [Obsolete]
    [SerializeField]
    private string DeadDropName;
    [Obsolete]
    [SerializeField]
    private string DeadDropDescription;
    public string DeadDropId => _deadDropId;
    public string Name => LocalizedName.GetLocalizedString();
    public string Description => LocalizedDescription.GetLocalizedString();
    public Guid GUID { get; protected set; }

    [Button]
    public void RegenerateGUID();
    protected virtual void Awake();
    protected virtual void Start();
    public void SetGUID(Guid guid);
    public void OnDestroy();
    public static DeadDrop GetRandomEmptyDrop(Vector3 origin);
    private void UpdateDeadDrop();
}