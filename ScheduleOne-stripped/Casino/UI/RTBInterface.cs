using System;
using System.Collections;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Money;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.Casino.UI;
public class RTBInterface : Singleton<RTBInterface>
{
    [Header("References")]
    public Canvas Canvas;
    public GameObject Container;
    public CasinoGamePlayerDisplay PlayerDisplay;
    public CasinoGameBetPanel BetPanel;
    public TextMeshProUGUI StatusLabel;
    public TextMeshProUGUI WinningsMultiplierLabel;
    public UIScreen UIScreen;
    public UIPanel AnswerPanel;
    [Header("Question and answers")]
    public TextMeshProUGUI QuestionLabel;
    public Slider TimerSlider;
    public Button[] AnswerButtons;
    public TextMeshProUGUI[] AnswerLabels;
    public Button ForfeitButton;
    [SerializeField]
    private SmartLocalizeStringEvent _forfeitLabel;
    public Animation QuestionContainerAnimation;
    public AnimationClip QuestionContainerFadeIn;
    public AnimationClip QuestionContainerFadeOut;
    public CanvasGroup QuestionCanvasGroup;
    public RectTransform SelectionIndicator;
    [Header("Localization")]
    [SerializeField]
    private EnumLocalizedStringReferencer<RTBGameController.EStage> _stageDescriptions;
    [SerializeField]
    private EnumLocalizedStringReferencer<RTBGameController.EStage> _stageQuestions;
    [SerializeField]
    private LocalizedString _redLocalized;
    [SerializeField]
    private LocalizedString _blackLocalized;
    [SerializeField]
    private LocalizedString _higherLocalized;
    [SerializeField]
    private LocalizedString _lowerLocalized;
    [SerializeField]
    private LocalizedString _insideLocalized;
    [SerializeField]
    private LocalizedString _outsideLocalized;
    [SerializeField]
    private LocalizedString _heartsLocalized;
    [SerializeField]
    private LocalizedString _clubsLocalized;
    [SerializeField]
    private LocalizedString _diamondsLocalized;
    [SerializeField]
    private LocalizedString _spadesLocalized;
    public UnityEvent onCorrect;
    public UnityEvent onFinalCorrect;
    public UnityEvent onIncorrect;
    public RTBGameController CurrentGame { get; private set; }

    protected override void Awake();
    private void Update();
    private string GetStatusText();
    public void Open(RTBGameController game);
    public void Close();
    private void QuestionReady(RTBGameController.EStage stage);
    private void AnswerButtonClicked(int index);
    private void ForfeitClicked();
    private void QuestionDone();
    private void LocalPlayerExitRound();
    private void Correct();
    private void Incorrect();
    private void ReadyButtonClicked();
    private void GetQuestionsAndAnswers(RTBGameController.EStage stage, out string question, out string[] answers);
}