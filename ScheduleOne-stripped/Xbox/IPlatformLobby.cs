using System;

namespace ScheduleOne.Xbox;
public interface IPlatformLobby
{
    bool IsHost { get; }

    LobbyState CurrentState { get; }

    event Action<string> OnJoinRequested;
    event Action<LobbyState> OnLobbyStateChanged;
    event Action OnLobbyLost;
    void CreateLobby(Action<bool> onComplete);
    void JoinLobby(string joinToken, Action<bool> onComplete);
    void LeaveLobby();
    void ShowInvite();
    void SetLobbyState(LobbyState state);
    void SetJoinable(bool joinable);
}