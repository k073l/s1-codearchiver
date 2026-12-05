using ScheduleOne.DevUtilities;
using ScheduleOne.Economy;
using ScheduleOne.ItemFramework;
using ScheduleOne.Map;
using ScheduleOne.Money;
using ScheduleOne.NPCs;
using ScheduleOne.NPCs.Relation;
using ScheduleOne.UI.Phone.Map;
using ScheduleOne.Variables;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI.Phone.ContactsApp;
public class ContactsDetailPanel : MonoBehaviour
{
    [Header("Settings")]
    public Color DependenceColor_Min;
    public Color DependenceColor_Max;
    [Header("References")]
    public TextMeshProUGUI NameLabel;
    public TextMeshProUGUI TypeLabel;
    public TextMeshProUGUI UnlockHintLabel;
    public RectTransform RelationshipContainer;
    public Scrollbar RelationshipScrollbar;
    public TextMeshProUGUI RelationshipLabel;
    public RectTransform AddictionContainer;
    public Scrollbar AddictionScrollbar;
    public TextMeshProUGUI AddictionLabel;
    public RectTransform DebtContainer;
    public TextMeshProUGUI DebtLabel;
    public RectTransform PropertiesContainer;
    public TextMeshProUGUI PropertiesLabel;
    public RectTransform MostPurchasedProductsContainer;
    public TextMeshProUGUI MostPurchasedProductsLabel;
    [SerializeField]
    private TextMeshProUGUI _noRecentPurchasesLabel;
    public RectTransform TotalSpentContainer;
    public TextMeshProUGUI TotalSpentLabel;
    public Button ShowOnMapButton;
    public RectTransform StandardsContainer;
    public Image StandardsStar;
    public TextMeshProUGUI StandardsLabel;
    [Header("Fonts")]
    [SerializeField]
    private ColorFont _generalColorFont;
    [SerializeField]
    private ColorFont _proudctColorFont;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _supplierTypeString;
    [SerializeField]
    private LocalizedString _dealerTypeString;
    [SerializeField]
    private LocalizedString _customerTypeString;
    [SerializeField]
    private LocalizedString _unlockHintSupplierString;
    [SerializeField]
    private LocalizedString _unlockHintDealerString;
    [SerializeField]
    private LocalizedString _dealerCanBeHiredString;
    [SerializeField]
    private LocalizedString _unlockHintCustomerString;
    private POI poi;
    private const int MAX_PURCHASED_PRODUCTS_DISPLAYED;
    public NPC SelectedNPC { get; protected set; }

    public void Open(NPC npc);
    public void ShowOnMap();
}