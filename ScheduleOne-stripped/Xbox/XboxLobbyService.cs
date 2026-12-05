using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ScheduleOne.DevUtilities;
using ScheduleOne.Networking;
using ScheduleOne.Persistence;
using Unity.XGamingRuntime;
using Unity.XGamingRuntime.Interop;
using UnityEngine;

namespace ScheduleOne.Xbox;
public class XboxLobbyService : MonoBehaviour, ILobbyService
{
    [Serializable]
    private class LobbyPropertiesWrapper
    {
        public LobbyState state;
    }

    public const string LobbyTemplate;
    private const string StateProperty;
    private XUserHandle _localUser;
    private XblContextHandle _xblContext;
    private ulong _xuid;
    private int _lobbySeq;
    private bool _initialised;
    private bool _isInLobby;
    private bool _wantsHost;
    private bool _seenHost;
    private ulong _hostXuid;
    private LobbyState _currentState;
    private Action<bool> _createCallback;
    private int _lastHandledSeq;
    private XblMultiplayerSessionReference _lastLobbyRef;
    private readonly List<LobbyMember> _members;
    private XGameInviteRegistrationToken _inviteToken;
    private XGameProtocolActivationToken _protocolToken;
    private string _pendingActivationUri;
    private string _lastDispatchedHandle;
    private bool _activationRegistered;
    private readonly object _activationLock;
    private readonly Queue<string> _activationQueue;
    public ELobbyState CurrentLobbyState => _currentState.Phase;
    public bool IsHost { get; private set; }
    public bool IsInLobby => _isInLobby;
    public int PlayerCount => _members.Count;
    public bool HasLeftLobby { get; set; }

    public event Action<ELobbyState> OnLobbyStateChanged;
    public event Action OnLobbyJoined;
    public event Action OnLobbyLeft;
    public event Action OnLobbyMembersChanged;
    public event Action OnLobbyCreated;
    public event Action OnLobbyCreateStart;
    public event Action OnLobbyJoinStart;
    public event Action<string> OnLobbyCreateFail;
    public event Action<string> OnLobbyJoinFail;
    public event Action<string> OnLobbyDisconnected;
    public event Action OnHostChanged;
    public void SetUserAndContext(XUserHandle user, XblContextHandle xblContext, ulong xuid);
    public void Initialize();
    private void ResetDispatchHandle();
    private void Update();
    public void RegisterForActivation();
    public void CreateLobby(int maxPlayers);
    public void JoinLobby(string joinToken);
    public void LeaveLobby();
    public void ResetLocalState();
    private void TryClaimHost();
    private void RunHostCheck();
    public void OpenInviteUI();
    private string ParseHandle(string uri);
    private void OnActivationUri(IntPtr context, string uri);
    private void DrainActivations();
    private static bool IsMultiplayerUri(string uri);
    private void DispatchActivation(string uri);
    public void SetLobbyState(ELobbyState state);
    private void UpdateLobbyData();
    private void ReadLobbyState();
    public void SetJoinable(bool joinable);
    public string GetJoinCode();
    public List<string> GetPlayerIds();
    private void CacheLobbyReference();
    private void CheckStillInLobby();
    private IEnumerator DoStillInLobbyCheck(Action<bool> onResult);
    private void HandleEvent(XblMultiplayerEvent e);
    private void HandleUserAdded(XblMultiplayerEvent e);
    private void HandleUserRemoved(XblMultiplayerEvent e);
    private void HandleJoinLobbyCompleted(XblMultiplayerEvent e);
    private void HandleHostChanged(XblMultiplayerEvent e);
    private void HandleDisconnected(XblMultiplayerEvent e);
    private void RefreshMembers();
    public void OnJoinCodeGenerated(string joinCode);
    private void OnApplicationQuit();
    public void OnSuspending();
    public void OnConstrained();
    public void OnResumedFromConstrained();
    public void OnResumedFromSuspension();
    private void OnDestroy();
}