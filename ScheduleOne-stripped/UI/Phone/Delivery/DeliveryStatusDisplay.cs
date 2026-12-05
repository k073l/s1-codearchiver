using ScheduleOne.Delivery;
using ScheduleOne.DevUtilities;
using ScheduleOne.ItemFramework;
using ScheduleOne.Localization;
using ScheduleOne.UI.Items;
using ScheduleOne.UI.Shop;
using ScheduleOne.UI.Tooltips;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI.Phone.Delivery;
public class DeliveryStatusDisplay : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField]
    private ItemEntryUI ItemEntryPrefab;
    [Header("References")]
    public TextMeshProUGUI DestinationLabel;
    [SerializeField]
    private SmartLocalizeStringEvent _loadingDockLocalizer;
    public TextMeshProUGUI ShopLabel;
    [SerializeField]
    private TextMeshProUGUI _shopDescriptionLabel;
    public Image StatusImage;
    public TextMeshProUGUI StatusLabel;
    public Tooltip StatusTooltip;
    public RectTransform ItemEntryContainer;
    public Animation FlashAnimation;
    public GameObject FlashObject;
    [SerializeField]
    private SmartLocalizeStringEvent _excessItemsLabel;
    [Header("Settings")]
    [SerializeField]
    private int _maxItemsShown;
    public Color StatusColor_Transit;
    public Color StatusColor_Waiting;
    public Color StatusColor_Arrived;
    [Header("UI")]
    [SerializeField]
    private UISelectable _selectable;
    [Header("Fonts")]
    [SerializeField]
    private ColorFont _shopTextColorFont;
    public DeliveryInstance DeliveryInstance { get; private set; }
    public UISelectable Selectable => _selectable;

    public void AssignDelivery(DeliveryInstance instance);
    public void RefreshStatus();
    public void Flash();
    private void OnDisable();
}