using ScheduleOne.DevUtilities;
using ScheduleOne.Dialogue;
using ScheduleOne.Localization;
using ScheduleOne.Money;
using ScheduleOne.UI;
using ScheduleOne.Variables;
using ScheduleOne.VoiceOver;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.NPCs.CharacterClasses;
public class Mick : NPC
{
    [SerializeField]
    private EnumLocalizedStringVariantsReferencer<PawnShopInterface.EPawnShopOwnerLine> _pawnShopLines;
    [SerializeField]
    private LocalizedString _pawnShopBlockedLocalized;
    private bool NetworkInitialize___EarlyScheduleOne_002ENPCs_002ECharacterClasses_002EMickAssembly_002DCSharp_002Edll_Excuted;
    private bool NetworkInitialize__LateScheduleOne_002ENPCs_002ECharacterClasses_002EMickAssembly_002DCSharp_002Edll_Excuted;
    protected override void Start();
    private bool CanPawn(out string reason);
    public void SayPawnshopLine(PawnShopInterface.EPawnShopOwnerLine lineType);
    public void SayPawnshopLine(PawnShopInterface.EPawnShopOwnerLine lineType, float amount);
    private bool TryGetVO(PawnShopInterface.EPawnShopOwnerLine lineType, out EVOLineType voType);
    public override void NetworkInitialize___Early();
    public override void NetworkInitialize__Late();
    public override void NetworkInitializeIfDisabled();
    public override void Awake();
}