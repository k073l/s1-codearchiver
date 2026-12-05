using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI.CharacterCustomization;
public class CharacterCustomizationCategory : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField]
    private LocalizedString _localizedName;
    [Header("References")]
    public TextMeshProUGUI TitleText;
    public Button BackButton;
    public ScrollRect ScrollRect;
    public UIContentPanel ContentPanel;
    private CharacterCustomizationUI ui;
    private CharacterCustomizationOption[] options;
    public UnityEvent onOpen;
    public UnityEvent onClose;
    public string CategoryName => _localizedName.GetLocalizedString();
    public bool IsOpen { get; private set; }

    private void Awake();
    public void Open();
    public void Back();
    private void OptionSelected(CharacterCustomizationOption option);
    private void OptionDeselected(CharacterCustomizationOption option);
    private void OptionPurchased(CharacterCustomizationOption option);
}