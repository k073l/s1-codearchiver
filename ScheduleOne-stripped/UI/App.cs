using System;
using System.Collections.Generic;
using ScheduleOne.Core.Localization;
using ScheduleOne.DevUtilities;
using ScheduleOne.PlayerScripts;
using ScheduleOne.UI.Phone;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ScheduleOne.UI;
public abstract class App<T> : PlayerSingleton<T> where T : PlayerSingleton<T>
{
    public enum EOrientation
    {
        Horizontal,
        Vertical
    }

    public static List<App<T>> Apps;
    [Header("Settings")]
    [SerializeField]
    private LocalizableString _appName;
    public Sprite AppIcon;
    public EOrientation Orientation;
    public bool AvailableInTutorial;
    public string IconLabel;
    [Header("References")]
    [SerializeField]
    protected RectTransform appContainer;
    protected RectTransform notificationContainer;
    protected TextMeshProUGUI notificationText;
    [SerializeField]
    protected UIScreen _screen;
    protected Button appIconButton;
    public string AppName => _appName.Value;
    public bool isOpen { get; protected set; }

    public static App<T> GetApp(int index);
    public override void OnStartClient(bool IsOwner);
    public bool AvailableInCurrentScene();
    protected override void Start();
    protected override void OnDestroy();
    private void Close();
    protected virtual void Update();
    private bool IsHoveringButton();
    private void GenerateHomeScreenIcon();
    public void SetNotificationCount(int amount);
    protected virtual void OnPhoneOpened();
    private void ShortcutClicked();
    private void Exit(ExitAction action);
    protected virtual void OnExit(ExitAction action);
    public virtual void SetOpen(bool open);
}