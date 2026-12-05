using System;
using System.Collections.Generic;

namespace ScheduleOne.Networking;
public class MockLobbyService : ILobbyService
{
    public bool IsInLobby => false;
    public bool IsHost => true;
    public int Version => 1;
    public int PlayerCount => 1;
    public ELobbyState CurrentLobbyState { get; private set; }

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
}