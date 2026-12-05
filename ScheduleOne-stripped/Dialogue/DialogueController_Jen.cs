using ScheduleOne.DevUtilities;
using ScheduleOne.ItemFramework;
using ScheduleOne.Localization;
using ScheduleOne.Money;
using ScheduleOne.NPCs.Relation;
using ScheduleOne.PlayerScripts;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Dialogue;
public class DialogueController_Jen : DialogueController
{
    public StorableItemDefinition KeyItem;
    public Conversation BuyKeyDialogue;
    public float MinRelationToBuyKey;
    [SerializeField]
    private LocalizedString _relationshipRequirementLocalized;
    protected override void Start();
    private bool CanBuyKey(out string invalidReason);
    public override string ModifyChoiceText(string choiceLabel, string choiceText);
    public override string ModifyDialogueText(string dialogueLabel, string dialogueText);
    public override bool CheckChoice(string choiceLabel, out string invalidReason);
    public override void ChoiceCallback(string choiceLabel);
}