using ScheduleOne.Core.Localization;
using ScheduleOne.DevUtilities;
using ScheduleOne.Interaction;
using ScheduleOne.ItemFramework;
using ScheduleOne.Map;
using ScheduleOne.Money;
using ScheduleOne.Storage;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

namespace ScheduleOne.Economy;
public class SupplierStash : MonoBehaviour
{
    [Header("Localization")]
    [SerializeField]
    private LocalizableString _localizedDescription;
    [SerializeField]
    private LocalizedString _suppliersStashLocalized;
    [SerializeField]
    private LocalizedString _stashSubtitleLocalized;
    [Header("References")]
    public Supplier Supplier;
    public StorageEntity Storage;
    public InteractableObject IntObj;
    public OptimizedLight Light;
    public POI StashPoI;
    public string Description => _localizedDescription.Value;
    public float CashAmount { get; private set; }

    private void Awake();
    protected virtual void Start();
    private void SupplierUnlocked();
    private void RecalculateCash();
    private void Interacted();
    public void RemoveCash(float amount);
    private void UpdateDeadDrop();
}