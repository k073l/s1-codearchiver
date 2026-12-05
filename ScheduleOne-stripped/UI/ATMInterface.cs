using System;
using System.Collections;
using System.Collections.Generic;
using ScheduleOne.Audio;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Money;
using ScheduleOne.PlayerScripts;
using ScheduleOne.State;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI;
public class ATMInterface : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    protected Canvas canvas;
    [SerializeField]
    protected GameObject uiContainer;
    [SerializeField]
    protected ATM atm;
    [SerializeField]
    protected AudioSourceController completeSound;
    [SerializeField]
    protected MonoState state;
    [Header("Menu")]
    [SerializeField]
    protected RectTransform menuScreen;
    [SerializeField]
    protected SmartLocalizeStringEvent _titleLabel;
    [SerializeField]
    protected Button menu_DepositButton;
    [SerializeField]
    protected Button menu_WithdrawButton;
    [Header("Top bar")]
    [SerializeField]
    protected TextMeshProUGUI depositLimitText;
    [SerializeField]
    protected TextMeshProUGUI onlineBalanceText;
    [SerializeField]
    protected TextMeshProUGUI cleanCashText;
    [SerializeField]
    protected RectTransform depositLimitContainer;
    [Header("Amount screen")]
    [SerializeField]
    protected RectTransform amountSelectorScreen;
    [SerializeField]
    protected TextMeshProUGUI _depositTitle;
    [SerializeField]
    protected TextMeshProUGUI _withdrawTitle;
    [SerializeField]
    protected List<Button> amountButtons;
    [SerializeField]
    private SmartLocalizeStringEvent _maxButtonLocalizeEvent;
    [SerializeField]
    protected TextMeshProUGUI amountLabelText;
    [SerializeField]
    protected RectTransform amountBackground;
    [SerializeField]
    protected RectTransform selectedButtonIndicator;
    [SerializeField]
    protected Button confirmAmountButton;
    [SerializeField]
    protected TextMeshProUGUI confirmButtonText;
    [Header("Processing screen")]
    [SerializeField]
    protected RectTransform processingScreen;
    [SerializeField]
    protected RectTransform processingScreenIndicator;
    [Header("Success screen")]
    [SerializeField]
    protected RectTransform successScreen;
    [SerializeField]
    protected SmartLocalizeStringEvent _depositConfirmationLabel;
    [SerializeField]
    protected SmartLocalizeStringEvent _withdrawConfirmationLabel;
    [SerializeField]
    protected Button doneButton;
    [Header("Custom UI")]
    [SerializeField]
    protected UIScreen UIScreen;
    [SerializeField]
    protected UIContentPanel MenuPanel;
    [SerializeField]
    protected UIContentPanel AmountSelectorPanel;
    [SerializeField]
    protected UIContentPanel SuccessPanel;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _depositButtonLocalized;
    [SerializeField]
    private LocalizedString _withdrawButtonLocalized;
    private RectTransform activeScreen;
    public static int[] amounts;
    private bool depositing;
    private int selectedAmountIndex;
    private float selectedAmount;
    public bool IsOpen { get; protected set; }
    private float relevantBalance { get; }
    private static float remainingAllowedDeposit => 10000f - ATM.WeeklyDepositSum;

    private void Awake();
    private void OnDestroy();
    protected virtual void Start();
    private void PlayerSpawned();
    protected virtual void Update();
    protected virtual void LateUpdate();
    public void Open();
    private void Close();
    private void OnClose();
    public virtual void Exit(ExitAction action);
    public void SetActiveScreen(RectTransform screen);
    private void DefaultAmountSelection();
    public void DepositButtonPressed();
    public void WithdrawButtonPressed();
    public void CancelAmountSelection();
    public void AmountSelected(int amountIndex);
    private void SetSelectedAmount(float amount);
    public static float GetAmountFromIndex(int index, bool depositing);
    private void UpdateAvailableAmounts();
    public void AmountConfirmed();
    public void ChangeAmount(float amount);
    protected IEnumerator ProcessTransaction(float amount, bool depositing);
    public void DoneButtonPressed();
    public void ReturnToMenuButtonPressed();
}