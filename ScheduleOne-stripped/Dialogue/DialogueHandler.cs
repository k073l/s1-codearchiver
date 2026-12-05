using System;
using System.Collections;
using System.Collections.Generic;
using FishNet.Object;
using ScheduleOne.DevUtilities;
using ScheduleOne.NPCs;
using ScheduleOne.NPCs.Framework;
using ScheduleOne.PlayerScripts;
using ScheduleOne.UI;
using ScheduleOne.VoiceOver;
using UnityEngine;
using UnityEngine.Events;

namespace ScheduleOne.Dialogue;
public class DialogueHandler : MonoBehaviour
{
    public const float WorldspaceDialogueDurationPerCharacter;
    public const float WorldspaceDialogueMinDuration;
    public const float WorldspaceDialogueMaxDuration;
    [Header("References")]
    public Transform LookPosition;
    [SerializeField]
    private WorldspaceDialogueRenderer WorldspaceRend;
    [HideInInspector]
    public List<DialogueChoiceData> CurrentChoices;
    [Header("Events")]
    public DialogueEvent[] DialogueEvents;
    public UnityEvent onConversationStart;
    public UnityEvent<string> onDialogueNodeDisplayed;
    public UnityEvent<string> onDialogueChoiceChosen;
    [SerializeField]
    protected List<Conversation> dialogueContainers;
    protected List<NodeLinkData> tempLinks;
    protected bool skipNextDialogueBehaviourEnd;
    protected List<DialogueChoiceData> finalChoices;
    private RuntimeDialogueCollection _runtimeDialogueCollection;
    private List<string> _requiredDialogueKeys;
    private bool passChecked;
    public static Conversation ActiveDialogue { get; private set; }
    public static DialogueNodeData ActiveDialogueNode { get; private set; }
    public bool IsDialogueInProgress { get; private set; }
    public NPC NPC { get; protected set; }
    protected DialogueCanvas canvas => Singleton<DialogueCanvas>.Instance;

    public event Action OnDialogueEnd;
    protected virtual void Awake();
    public void Initialize(NPCData npcData);
    public void Deinitialize();
    public string GetDialogueLine(string key);
    public string GetDialogueLine(string key, out int variantIndex);
    public string GetDialogueLine(string key, int variantIndex, bool fallbackToOtherVariant = true);
    public bool DoesDialogueKeyExist(string key);
    public bool TryGetDialogueLine(string key, out string line);
    public void AddRequiredDialogueKey(params string[] keys);
    private void RecheckRequiredDialogueKeys();
    public void StartDialogue(Conversation container);
    public void StartDialogue(Conversation dialogueContainer, bool enableDialogueBehaviour = true, string entryNodeLabel = "ENTRY");
    public void StartDialogue(string dialogueContainerName, bool enableDialogueBehaviour = true, string entryNodeLabel = "ENTRY");
    public virtual void EndDialogue();
    public void SkipNextDialogueBehaviourEnd();
    protected virtual DialogueNodeData FinalizeDialogueNode(DialogueNodeData data);
    public void ShowNode(DialogueNodeData node);
    private void EvaluateBranch(BranchNodeData node);
    public void ChoiceSelected(int choiceIndex);
    public void ContinueSubmitted();
    public virtual bool CheckChoice(string choiceLabel, out string invalidReason);
    public virtual bool ShouldChoiceBeShown(string choiceLabel);
    protected virtual int CheckBranch(string branchLabel);
    protected virtual string ModifyDialogueText(string dialogueLabel, string dialogueText);
    protected virtual string ModifyChoiceText(string choiceLabel, string choiceText);
    protected virtual void ChoiceCallback(string choiceLabel);
    protected virtual void DialogueCallback(string dialogueLabel);
    protected virtual void ModifyChoiceList(string dialogueLabel, ref List<DialogueChoiceData> existingChoices);
    protected void CreateRuntimeLink(string baseNodeLabel, DialogueChoiceData choice, string targetNodeLabel);
    protected void CreateRuntimeLink(string baseNodeLabel, string choiceGUID, string targetNodeLabel);
    private NodeLinkData GetLink(string baseChoiceOrOptionGUID);
    public virtual void Hovered();
    public virtual void Interacted();
    public void ShowWorldspaceDialogue(string dialogueKey);
    public void ShowWorldspaceDialogue(string dialogueKey, float duration);
    public void HideWorldspaceDialogue();
    public void ShowRawWorldspaceText(string rawText, float duration);
    private void ShowWorldspaceDialogueInternal(string rawText, float duration);
}