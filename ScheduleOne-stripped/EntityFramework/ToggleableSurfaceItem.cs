using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Object;
using FishNet.Object.Delegating;
using FishNet.Serializing;
using FishNet.Transporting;
using ScheduleOne.Interaction;
using ScheduleOne.Persistence.Datas;
using UnityEngine;
using UnityEngine.Events;

namespace ScheduleOne.EntityFramework;
public class ToggleableSurfaceItem : SurfaceItem
{
    public enum EStartupAction
    {
        None,
        TurnOn,
        TurnOff,
        Toggle
    }

    [Header("Settings")]
    public EStartupAction StartupAction;
    [Header("References")]
    [SerializeField]
    private InteractableObject _interactable;
    public UnityEvent onTurnedOn;
    public UnityEvent onTurnedOff;
    public UnityEvent onTurnOnOrOff;
    private bool NetworkInitialize___EarlyScheduleOne_002EEntityFramework_002EToggleableSurfaceItemAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002EEntityFramework_002EToggleableSurfaceItemAssembly_002DCSharp_002Edll_Excuted;
    public bool IsOn { get; private set; }

    public override void Awake();
    public override void OnSpawnServer(NetworkConnection connection);
    public void Toggle();
    public void TurnOn(bool network = true);
    public void TurnOff(bool network = true);
    [ServerRpc(RunLocally = true, RequireOwnership = false)]
    private void SendIsOn(bool on);
    [ObserversRpc(RunLocally = true)]
    [TargetRpc]
    private void SetIsOn(NetworkConnection conn, bool on);
    private void UpdateInteractable();
    public override BuildableItemData GetBaseData();
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    private void RpcWriter___Server_SendIsOn_1140765316(bool on);
    private void RpcLogic___SendIsOn_1140765316(bool on);
    private void RpcReader___Server_SendIsOn_1140765316(PooledReader PooledReader0, Channel channel, NetworkConnection conn);
    private void RpcWriter___Observers_SetIsOn_214505783(NetworkConnection conn, bool on);
    private void RpcLogic___SetIsOn_214505783(NetworkConnection conn, bool on);
    private void RpcReader___Observers_SetIsOn_214505783(PooledReader PooledReader0, Channel channel);
    private void RpcWriter___Target_SetIsOn_214505783(NetworkConnection conn, bool on);
    private void RpcReader___Target_SetIsOn_214505783(PooledReader PooledReader0, Channel channel);
    protected override void Awake_UserLogic_ScheduleOne_002EEntityFramework_002EToggleableSurfaceItem_Assembly_002DCSharp_002Edll();
}