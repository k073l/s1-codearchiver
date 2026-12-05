using System.Linq;
using ScheduleOne.DevUtilities;
using ScheduleOne.ItemFramework;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Quests;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Dialogue;
public class DialogueController_ArmsDealer : DialogueController
{
    public ItemDefinition RDX;
    public ItemDefinition Bomb;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _missingItemLocalized;
    private Quest_DefeatCartel questDefeatCartel;
    protected override void Start();
    public override bool CheckChoice(string choiceLabel, out string invalidReason);
    public override string ModifyDialogueText(string dialogueLabel, string dialogueText);
    private void TradeRDXForBomb();
}