using System.Collections.Generic;
using System.Linq;
using ScheduleOne.DevUtilities;
using ScheduleOne.Money;
using ScheduleOne.NPCs.CharacterClasses;

namespace ScheduleOne.Dialogue;
public class DialogueHandler_VehicleSalesman : ControlledDialogueHandler
{
    public Jeremy Salesman;
    private Jeremy.DealershipListing _selectedVehicle;
    protected override void ModifyChoiceList(string dialogueLabel, ref List<DialogueChoiceData> existingChoices);
    protected override string ModifyChoiceText(string choiceLabel, string choiceText);
    public override bool CheckChoice(string choiceLabel, out string invalidReason);
    protected override void ChoiceCallback(string choiceLabel);
    private bool TryGetListing(string vehicleCode, out Jeremy.DealershipListing listing);
    protected override int CheckBranch(string branchLabel);
    protected override string ModifyDialogueText(string dialogueLabel, string dialogueText);
}