using System;
using System.Collections.Generic;

namespace ScheduleOne.Networking;
public interface ILobbyService
{
    bool IsInLobby { get; }

    bool IsHost { get; }

    int PlayerCount { get; }

    ELobbyState CurrentLobbyState { get; }

    event Action OnLobbyCreateStart;
    event Action OnLobbyCreated;
    event Action<string> OnLobbyCreateFail;
    event Action OnLobbyJoinStart;
    event Action OnLobbyJoined;
    event Action<string> OnLobbyJoinFail;
    event Action OnLobbyLeft;
    event Action<string> OnLobbyDisconnected;
    event Action<ELobbyState> OnLobbyStateChanged;
    event Action OnLobbyMembersChanged;
    void Initialize();
    void CreateLobby(int maxPlayers);
    void JoinLobby(string lobbyId);
    void LeaveLobby();
    void SetLobbyState(ELobbyState newState);
    void OpenInviteUI();
    List<string> GetPlayerIds();
    string GetJoinCode();
}