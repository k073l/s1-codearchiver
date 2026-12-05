using System;
using System.Collections;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Networking;
using ScheduleOne.Persistence;
using ScheduleOne.Platform;
using ScheduleOne.Preferences;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ScheduleOne.UI.Multiplayer;
public class LobbyInterface : Singleton<LobbyInterface>
{
    [Header("References")]
    public RectTransform Container;
    [SerializeField]
    private SmartLocalizeStringEvent _lobbyTitle;
    public LobbyEntryUI[] PlayerSlots;
    public Button InviteButton;
    public Button LeaveButton;
    public GameObject InviteHint;
    public UIPanel Panel;
    [SerializeField]
    private GameObject _lobbyCreationInProgressIndicator;
    private UIScreen AttachedScreen;
    private Lobby Lobby => Singleton<Lobby>.Instance;

    protected override void Start();
    protected override void OnDestroy();
    private void LateUpdate();
    public void LeaveClicked();
    public void InviteClicked();
    private void DisplayPlayer(int index, string playerID);
    private void ClearPlayer(int index);
    private void UpdateUI();
    private void UpdateButtons();
    private void UpdatePlayers();
    public void AttachToScreen(UIScreen screen);
    public void DetachFromScreen();
    private void ShowProgressIndicator();
}