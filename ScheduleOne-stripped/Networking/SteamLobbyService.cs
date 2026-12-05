using System;
using System.Collections.Generic;
using System.Linq;
using Steamworks;
using UnityEngine;

namespace ScheduleOne.Networking;
public class SteamLobbyService : ILobbyService
{
    private const string LobbyStateKey;
    private const string JoinCodeKey;
    private CSteamID[] _players;
    private Callback<LobbyCreated_t> _lobbyCreatedCallback;
    private Callback<LobbyEnter_t> _lobbyEnteredCallback;
    private Callback<LobbyChatUpdate_t> _chatUpdateCallback;
    private Callback<GameLobbyJoinRequested_t> _gameLobbyJoinRequestedCallback;
    private Callback<LobbyDataUpdate_t> _lobbyDataUpdateCallback;
    public bool IsInLobby => _lobbyID != 0;
    public bool IsHost { get; }
    public int PlayerCount { get; }
    public ELobbyState CurrentLobbyState { get; private set; }
    private ulong _lobbyID { get; set; }
    private CSteamID _lobbySteamID => new CSteamID(_lobbyID);
    private CSteamID _localPlayerID { get; set; } = CSteamID.Nil;

    public event Action OnLobbyCreateStart;
    public event Action OnLobbyCreated;
    public event Action<string> OnLobbyCreateFail;
    public event Action OnLobbyJoinStart;
    public event Action OnLobbyJoined;
    public event Action<string> OnLobbyJoinFail;
    public event Action OnLobbyLeft;
    public event Action<string> OnLobbyDisconnected;
    public event Action<ELobbyState> OnLobbyStateChanged;
    public event Action OnLobbyMembersChanged;
    public void Initialize();
    public void CreateLobby(int maxPlayers);
    public void JoinLobby(string lobbyId);
    public void LeaveLobby();
    public void SetLobbyState(ELobbyState newState);
    public void OpenInviteUI();
    public List<string> GetPlayerIds();
    public string GetJoinCode();
    private void UpdateLobbyMembers();
    private void SetLobbyData(string key, string value);
    private string GetLobbyData(string key);
    private unsafe void LobbyCreated(LobbyCreated_t result);
    private void LobbyEntered(LobbyEnter_t result);
    private void PlayerEnterOrLeave(LobbyChatUpdate_t result);
    private unsafe void LobbyJoinRequested(GameLobbyJoinRequested_t result);
    private void OnLobbyDataUpdate(LobbyDataUpdate_t result);
}