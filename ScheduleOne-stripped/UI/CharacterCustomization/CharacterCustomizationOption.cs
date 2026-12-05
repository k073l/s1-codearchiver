using ScheduleOne.Core.Avatar;
using ScheduleOne.DevUtilities;
using ScheduleOne.Levelling;
using ScheduleOne.Money;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI.CharacterCustomization;
public class CharacterCustomizationOption : MonoBehaviour
{
    public AvatarObject AvatarObject;
    public float Price;
    public bool RequireLevel;
    public FullRank RequiredLevel;
    [Header("References")]
    public TextMeshProUGUI NameLabel;
    public TextMeshProUGUI PriceLabel;
    public TextMeshProUGUI LevelLabel;
    public RectTransform LockDisplay;
    public Button MainButton;
    public UISelectable MainSelectable;
    public Button BuyButton;
    public RectTransform OwnedIndicator;
    [Header("Events")]
    public UnityEvent onSelect;
    public UnityEvent onDeselect;
    public UnityEvent onPurchase;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _noneLocalized;
    [SerializeField]
    private LocalizedString _freeLocalized;
    private bool selected;
    private CharacterCustomizationCategory _parentCategory;
    public string Name { get; }
    public CharacterCustomizationCategory ParentCategory => _parentCategory;
    public bool purchased { get; private set; }
    private bool purchaseable { get; }

    private void Awake();
    private void Update();
    private void Start();
    private void Selected();
    private void Deselected();
    private void Purchased();
    private void UpdatePriceColor();
    public void SetSelected(bool _selected);
    public void SetPurchased(bool _purchased);
    private void UpdateUI();
    public void ParentCategoryClosed();
    public void SiblingOptionSelected(CharacterCustomizationOption option);
    public void SiblingOptionPurchased(CharacterCustomizationOption option);
}