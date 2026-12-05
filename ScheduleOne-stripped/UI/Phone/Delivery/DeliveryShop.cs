using System;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.Configuration;
using ScheduleOne.Delivery;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Money;
using ScheduleOne.Property;
using ScheduleOne.UI.Shop;
using ScheduleOne.Variables;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI.Phone.Delivery;
public class DeliveryShop : MonoBehaviour
{
    [Header("References")]
    public Button BackButton;
    public RectTransform ListingContainer;
    public TextMeshProUGUI DeliveryFeeLabel;
    public TextMeshProUGUI ItemTotalLabel;
    public TextMeshProUGUI OrderTotalLabel;
    public TextMeshProUGUI DeliveryTimeLabel;
    public Button OrderButton;
    public TextMeshProUGUI OrderButtonNote;
    [SerializeField]
    private TMP_Dropdown _destinationDropdown;
    [SerializeField]
    private TMP_Dropdown _loadingDockDropdown;
    [SerializeField]
    private TextMeshProUGUI _titleLabel;
    [SerializeField]
    private TextMeshProUGUI _descriptionLabel;
    [Header("Settings")]
    public string MatchingShopInterfaceCode;
    public bool AvailableByDefault;
    public ListingEntry ListingEntryPrefab;
    [Header("Localized Strings")]
    [SerializeField]
    private LocalizedString _deliveryAlreadyInProgress;
    [SerializeField]
    private LocalizedString _insufficientFunds;
    [SerializeField]
    private LocalizedString _selectDestination;
    [SerializeField]
    private LocalizedString _selectLoadingDock;
    [SerializeField]
    private LocalizedString _noLoadingDocks;
    [SerializeField]
    private LocalizedString _orderTooLarge;
    [Header("Screens")]
    [SerializeField]
    private List<UIPanel> _panels;
    [SerializeField]
    private UIPanel _entriesPanel;
    private List<ListingEntry> listingEntries;
    private ScheduleOne.Property.Property destinationProperty;
    private int loadingDockIndex;
    private Action<DeliveryShop> _onSelect;
    public ShopInterface MatchingShop { get; private set; }
    public bool IsOpen { get; private set; }
    public Action<DeliveryShop> OnSelect { get; set; }
    public List<UIPanel> Panels => _panels;

    public void Initialize();
    private void Update();
    public void Open();
    public void Close();
    public void SubmitOrder(string originalDeliveryID);
    private int GetDeliveryTime(int itemCount);
    public void Reorder(DeliveryReceipt receipt);
    public bool CanReorder(DeliveryReceipt receipt, out string reason);
    public float GetDeliveryCost(DeliveryReceipt receipt);
    public void RefreshShop();
    public void ResetCart();
    private void RefreshCart();
    private void RefreshOrderButton();
    public bool CanOrder(out string reason);
    public bool HasActiveDelivery();
    public bool WillCartFitInVehicle();
    public void RefreshDestinationUI();
    private void DestinationDropdownSelected(int index);
    private List<ScheduleOne.Property.Property> GetPotentialDestinations();
    public void RefreshLoadingDockUI();
    private void LoadingDockDropdownSelected(int index);
    private float GetCartCost();
    private float GetDeliveryFee();
    private int GetOrderItemCount();
    private void RefreshEntryOrder();
    private void RefreshEntriesLocked();
}