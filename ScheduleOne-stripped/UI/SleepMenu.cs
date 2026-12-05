using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Localization;
using ScheduleOne.PlayerScripts;
using ScheduleOne.State;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI;
public class SleepMenu : Singleton<SleepMenu>
{
    [Header("References")]
    public Canvas Canvas;
    public RectTransform Container;
    public UIScreen UIScreen;
    public RectTransform MenuContainer;
    public TextMeshProUGUI CurrentTimeLabel;
    public Button SleepButton;
    public TextMeshProUGUI SleepButtonLabel;
    public MonoState MenuState;
    [SerializeField]
    private SmartLocalizeStringEvent _wakeTimeLocalizer;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _waitingForOthersLocalized;
    [SerializeField]
    private LocalizedString _sleepLocalized;
    public bool IsMenuOpen { get; protected set; }

    protected override void Awake();
    private void Exit(ExitAction action);
    public void OpenMenu();
    private void OnMenuClosed();
    public void Update();
    private void UpdateUI();
    private void UpdateSleepButton();
    private void SleepButtonPressed();
    private void OnSleepStart();
}