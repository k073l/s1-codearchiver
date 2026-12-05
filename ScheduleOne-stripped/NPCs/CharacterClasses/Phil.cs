using FishNet;
using ScheduleOne.DevUtilities;
using ScheduleOne.Economy;
using ScheduleOne.Messaging;
using ScheduleOne.NPCs.Relation;
using ScheduleOne.Variables;

namespace ScheduleOne.NPCs.CharacterClasses;
public class Phil : Supplier
{
    private const string ShroomInstructionsDialogueKey;
    private bool NetworkInitialize___EarlyScheduleOne_002ENPCs_002ECharacterClasses_002EPhilAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002ENPCs_002ECharacterClasses_002EPhilAssembly_002DCSharp_002Edll_Excuted;
    public override void Awake();
    protected override void OnMessageConversationAssigned();
    protected virtual void InstructionsRequested();
    protected override void SupplierUnlocked(NPCRelationData.EUnlockType type, bool notify);
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    protected override void Awake_UserLogic_ScheduleOne_002ENPCs_002ECharacterClasses_002EPhil_Assembly_002DCSharp_002Edll();
}