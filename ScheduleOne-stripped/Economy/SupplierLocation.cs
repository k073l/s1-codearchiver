using System;
using System.Collections.Generic;
using ScheduleOne.Core.Localization;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Map;
using ScheduleOne.Storage;
using UnityEngine;
using UnityEngine.Serialization;

namespace ScheduleOne.Economy;
public class SupplierLocation : MonoBehaviour, IGUIDRegisterable
{
    public static List<SupplierLocation> AllLocations;
    [SerializeField]
    private LocalizableString _localizedDescription;
    [Header("Settings")]
    [SerializeField]
    private string _guid;
    [Header("References")]
    public Transform GenericContainer;
    public Transform SupplierStandPoint;
    public WorldStorageEntity[] DeliveryBays;
    public POI PoI;
    private SupplierLocationConfiguration[] configs;
    [Header("Obsolete")]
    [SerializeField]
    [FormerlySerializedAs("LocationName")]
    [Obsolete]
    private string _legacyName;
    [SerializeField]
    [FormerlySerializedAs("LocationDescription")]
    [Obsolete]
    private string _legacyDescription;
    public bool IsOccupied => (Object)(object)ActiveSupplier != (Object)null;
    public Supplier ActiveSupplier { get; private set; }
    public string LocationDescription => _localizedDescription.Value;
    public Guid GUID { get; protected set; }

    public void Awake();
    private void Start();
    private void OnSleep();
    private void OnDestroy();
    public void SetActiveSupplier(Supplier supplier);
    private void SetDeliveryBaysVisible(bool visible);
    public void SetGUID(Guid guid);
}