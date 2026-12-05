using System;
using System.Collections.Generic;
using ScheduleOne.Quests;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Economy;
public class DeliveryLocation : MonoBehaviour, IGUIDRegisterable
{
    [Header("Settings")]
    [SerializeField]
    private string _locationId;
    [SerializeField]
    private LocalizedString LocalizedName;
    [SerializeField]
    private LocalizedString LocalizedDescription;
    [SerializeField]
    private string StaticGUID;
    [Header("References")]
    public Transform CustomerStandPoint;
    public Transform TeleportPoint;
    [Header("Obsolete")]
    [Obsolete]
    [HideInInspector]
    private string LocationName;
    [Obsolete]
    [HideInInspector]
    private string LocationDescription;
    public List<Contract> ScheduledContracts { get; private set; } = new List<Contract>();
    public Guid GUID { get; protected set; }
    public string Name => LocalizedName.GetLocalizedString();
    public string Description => LocalizedDescription.GetLocalizedString();
    public string LocationId => _locationId;

    private void Awake();
    public void SetGUID(Guid guid);
}