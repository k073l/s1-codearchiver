using FishNet;
using ScheduleOne.Messaging;
using UnityEngine;

namespace ScheduleOne.NPCs.CharacterClasses;
public class UncleNelson : NPC
{
    private const string InitialMessageKey;
    private bool NetworkInitialize___EarlyScheduleOne_002ENPCs_002ECharacterClasses_002EUncleNelsonAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002ENPCs_002ECharacterClasses_002EUncleNelsonAssembly_002DCSharp_002Edll_Excuted;
    public override void Awake();
    public void SendInitialMessage();
    public void SetKnown();
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    protected override void Awake_UserLogic_ScheduleOne_002ENPCs_002ECharacterClasses_002EUncleNelson_Assembly_002DCSharp_002Edll();
}