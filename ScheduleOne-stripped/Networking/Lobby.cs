using System;
using System.Collections;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Persistence;
using ScheduleOne.UI.MainMenu;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ScheduleOne.Networking;
public class Lobby : PersistentSingleton<Lobby>
{
    public const int PlayerLimit;
    private ILobbyService _lobbyService;
    private bool _hasLocalPlayerStartedPrologueInCurrentLobby;
    private Coroutine _handleLobbyStateChangeRoutine;
    private ELobbyState _lastLobbyState;
    private bool _handledInitialLobbyState;
    public bool IsHost { get; }
    public bool IsHostOrSinglePlayer { get; }
    public ulong LobbyID { get; private set; }
    public bool IsInLobby { get; }
    public int PlayerCount { get; }
    public ELobbyState CurrentLobbyState { get; }
    public bool IsLobbyJoinInProgress { get; private set; }
    public bool IsLobbyCreationInProgress { get; private set; }

    public event Action OnLobbyJoinStarted;
    public event Action OnLobbyCreationStarted;
    public event Action OnLobbyChange;
    protected override void Awake();
    protected override void Start();
    private void OnApplicationQuit();
    public bool CanCurrentlyInvite();
    private void LobbyCreateStart();
    private void CreateLobbySuccess();
    private void CreateLobbyFailed(string error);
    private void LobbyJoinStart();
    private void LobbyJoined();
    private void LobbyJoinFailed(string error);
    private void LobbyLeft();
    private void LobbyDisconnected(string reason);
    private void ExitToMenuIfInGame();
    private void ResetLobbyState();
    private void LobbyMembersChanged();
    private void LobbyStateChanged(ELobbyState newState);
    private void HandleLobbyStateChange(ELobbyState newState);
    private void CreateLobbyService();
    public void TryOpenInviteInterface();
    public void CreateLobby();
    public void LeaveLobby();
    private string GetLaunchLobby();
    public List<string> GetLobbyMemberIDs();
    public void SetLobbyState(ELobbyState newState);
}