using System;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.DevUtilities;
using ScheduleOne.Economy;
using ScheduleOne.ItemFramework;
using ScheduleOne.Localization;
using ScheduleOne.Map;
using ScheduleOne.Money;
using ScheduleOne.Product;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ScheduleOne.UI.Phone.Messages;
public class DealerManagementApp : App<DealerManagementApp>
{
    private class InventoryItem
    {
        public string ID;
        public int Quantity;
        public int Quality;
        public InventoryItem(string id, int quantity, int quality);
    }

    [Header("References")]
    public TextMeshProUGUI NoDealersLabel;
    public RectTransform Content;
    public CustomerSelector CustomerSelector;
    [Header("Selector")]
    public Image SelectorImage;
    public Button BackButton;
    public Button NextButton;
    [SerializeField]
    private TMP_Dropdown _dropdown;
    [SerializeField]
    private Image _dropdownBackground;
    [SerializeField]
    private Image _dropdownCaptionImage;
    [SerializeField]
    private TextMeshProUGUI _dropDownCaptionText;
    [Header("Basic Info")]
    public TextMeshProUGUI CashLabel;
    public TextMeshProUGUI CutLabel;
    [Header("Inventory")]
    [SerializeField]
    private TextMeshProUGUI _inventoryTextLabel;
    [SerializeField]
    private RectTransform _inventoryEntryContainer;
    public RectTransform[] InventoryEntries;
    [Header("Customers")]
    [SerializeField]
    private SmartLocalizeStringEvent _assignedCustomers;
    public RectTransform[] CustomerEntries;
    public Button AssignCustomerButton;
    [Header("Fonts")]
    [SerializeField]
    private SpriteFont _uiGeneralSpriteFont;
    [SerializeField]
    private ColorFont _productColorFont;
    private List<Dealer> dealers;
    private bool _isOpen;
    public Dealer SelectedDealer { get; private set; }

    protected override void Awake();
    protected override void Start();
    protected override void OnDestroy();
    public void Refresh();
    public override void SetOpen(bool open);
    public void SetDisplayedDealer(Dealer dealer);
    private void AddDealer(Dealer dealer);
    private void AddCustomer(Customer customer);
    private void RemoveCustomer(Customer customer);
    private void BackPressed();
    private void NextPressed();
    public void AssignCustomer();
    private void RefreshDropdown();
    private void OnDropdownValueChanged(int value);
    private void OnDropdownOpen();
}