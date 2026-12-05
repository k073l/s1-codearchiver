using System;
using System.Collections;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Dialogue;
using ScheduleOne.PlayerScripts;
using ScheduleOne.State;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ScheduleOne.UI;
public class DialogueCanvas : Singleton<DialogueCanvas>
{
    private const int ChoiceCount;
    private const float TimePerChar;
    public static readonly Color32 RedTextColor;
    [Header("Prefabs")]
    [SerializeField]
    private DialogueChoiceButton _choicePrefab;
    [Header("References")]
    [SerializeField]
    private Canvas _canvas;
    [SerializeField]
    private RectTransform _container;
    [SerializeField]
    private RectTransform _choiceContainer;
    [SerializeField]
    private TextMeshProUGUI _dialogueText;
    [SerializeField]
    private DialogueChoiceButton _continueChoice;
    [SerializeField]
    private MonoState state;
    [SerializeField]
    private InputActionReference[] continueActions;
    [SerializeField]
    private UIScreen uiScreen;
    [SerializeField]
    private UIPanel uiPanel;
    private List<DialogueChoiceButton> _dialogueChoices;
    private DialogueHandler _currentHandler;
    private DialogueNodeData _currentNode;
    private Coroutine _dialogueRoutine;
    private bool _continuePressed;
    private bool _hasChoiceBeenSelected;
    private Coroutine choiceSelectionResidualCoroutine;
    public bool IsOpen => (Object)(object)_currentHandler != (Object)null;
    public bool SkipNextRollout { get; set; }

    protected override void Awake();
    private void SetupChoices();
    protected override void OnDestroy();
    public void DisplayDialogueNode(DialogueHandler diag, DialogueNodeData node, string dialogueText, List<DialogueChoiceData> choices);
    private void Update();
    private void OnInputDeviceChanged(GameInput.InputDeviceType newDeviceType);
    private void Exit(ExitAction action);
    protected IEnumerator RolloutDialogue(string text, List<DialogueChoiceData> choices);
    private IEnumerator SelectPanel(UISelectable selectable);
    private IEnumerator ChoiceSelectionResidual(DialogueChoiceButton choice, float fadeTime);
    private void StartDialogue(DialogueHandler handler);
    private void OnStateDeactivated();
    private void OnClose();
    private void ChoiceSelected(int choiceIndex);
    private bool IsChoiceValid(int choiceIndex, out string reason);
}