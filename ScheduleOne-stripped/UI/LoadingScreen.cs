using System.Collections;
using FishNet;
using ScheduleOne.Audio;
using ScheduleOne.Core;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Networking;
using ScheduleOne.Persistence;
using ScheduleOne.ScriptableObjects;
using ScheduleOne.State;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

namespace ScheduleOne.UI;
public class LoadingScreen : PersistentSingleton<LoadingScreen>
{
    public const float FADE_TIME;
    public const float BACKGROUND_IMAGE_TIME;
    public const float BACKGROUND_IMAGE_FADE_TIME;
    public StringDatabase LoadingMessagesDatabase;
    public Sprite[] BackgroundImages;
    public Sprite[] TutorialBackgroundImages;
    [Header("References")]
    public Canvas Canvas;
    public CanvasGroup Group;
    public TextMeshProUGUI LoadStatusLabel;
    [SerializeField]
    private SharedTableData _loadingMessagesTable;
    [SerializeField]
    private LocalizeStringEvent _loadingMessageLocalizer;
    public Image BackgroundImage1;
    public Image BackgroundImage2;
    public RectTransform TutorialContainer;
    public RectTransform CoopTutorialHint;
    public MonoState State;
    [Header("Localization")]
    [SerializeField]
    private EnumLocalizedStringReferencer<ELoadStatus> _loadStatusNames;
    [SerializeField]
    private LocalizedString _syncingText;
    [SerializeField]
    private LocalizedString _syncingTaskText;
    private int currentBackgroundImageIndex;
    private Coroutine fadeRoutine;
    private Coroutine animateBackgroundRoutine;
    private Coroutine scaleBackgroundRoutine;
    private bool isLoadingTutorial;
    public bool IsOpen { get; protected set; }
    public Sprite[] ContextualBackgroundImages { get; }

    protected override void Awake();
    protected void Update();
    public string GetLocalizedLoadStatusName(ELoadStatus status);
    public string GetSyncingText(string task);
    private string GetLoadStatusText(ELoadStatus status);
    [Button]
    public void TestOpen();
    public void Open(bool loadingTutorial = false);
    public void Close();
    private void OnSceneChange();
    private void AnimateBackground();
    private void Fade(float endAlpha);
}