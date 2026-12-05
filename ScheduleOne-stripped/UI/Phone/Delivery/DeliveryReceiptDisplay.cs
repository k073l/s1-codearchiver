using System;
using ScheduleOne.Delivery;
using ScheduleOne.DevUtilities;
using ScheduleOne.ItemFramework;
using ScheduleOne.Localization;
using ScheduleOne.Money;
using ScheduleOne.Property;
using ScheduleOne.UI.Items;
using ScheduleOne.UI.Shop;
using ScheduleOne.UI.Tooltips;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ScheduleOne.UI.Phone.Delivery;
public class DeliveryReceiptDisplay : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField]
    private ItemEntryUI ItemEntryPrefab;
    [Header("References")]
    [SerializeField]
    private TextMeshProUGUI _DestinationLabel;
    [SerializeField]
    private SmartLocalizeStringEvent _loadingDockLocalizer;
    [SerializeField]
    private TextMeshProUGUI _shopLabel;
    [SerializeField]
    private TextMeshProUGUI _shopDescriptionLabel;
    [SerializeField]
    private RectTransform _ItemEntryContainer;
    [SerializeField]
    private Button _ReorderButton;
    [SerializeField]
    private Tooltip _ReorderTooltip;
    [SerializeField]
    private TextMeshProUGUI _reorderPriceLabel;
    [SerializeField]
    private SmartLocalizeStringEvent _excessItemsLabel;
    [Header("Settings")]
    [SerializeField]
    private int _maxItemsShown;
    [Header("Fonts")]
    [SerializeField]
    private ColorFont _generalColorFont;
    [SerializeField]
    private ColorFont _shopTextColorFont;
    [Header("UI")]
    [SerializeField]
    private UISelectable _selectable;
    private DeliveryReceipt _receipt;
    private ItemEntryUI[] _itemEntries;
    private Action<DeliveryReceipt> _onSelect;
    public Button ReorderButton => _ReorderButton;
    public DeliveryReceipt Receipt => _receipt;
    public UISelectable Selectable => _selectable;

    public void Initialise();
    public void Set(DeliveryReceipt receipt, float deliveryCost, bool canAfford);
    public void SetTooltip(string tooltip);
    public void SetActiveTooltip(bool active);
    public void ForceActiveTooltip(bool active);
    public void SubscribeToOnSelect(Action<DeliveryReceipt> callback);
    public void UnsubscribeFromOnSelect(Action<DeliveryReceipt> callback);
}