using System;
using ScheduleOne.Core.Localization;
using ScheduleOne.Dialogue;
using ScheduleOne.Economy;
using UnityEngine;

namespace ScheduleOne.NPCs.Framework;
[Serializable]
public class DealerNPCData : NPCData
{
    [Header("Dealer Data")]
    public EDealerType DealerType;
    [Range(0f, 10000f)]
    public float SigningFee;
    [Range(0f, 1f)]
    public float SalesCutPercentage;
    public Conversation RecruitDialogue;
    public Conversation CollectCashDialogue;
    public Conversation AssignCustomersDialogue;
    [Header("Localization")]
    [SerializeField]
    private LocalizableString _unlockHint;
    public string UnlockHint => _unlockHint.Value;

    public override NPCData GetDeepCopy();
    private void PopulateDealerData(DealerNPCData data);
}