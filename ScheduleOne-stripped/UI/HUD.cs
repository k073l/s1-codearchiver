using System.Collections;
using System.Collections.Generic;
using ScheduleOne.Combat;
using ScheduleOne.DevUtilities;
using ScheduleOne.PlayerScripts;
using ScheduleOne.UI.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI;
public class HUD : Singleton<HUD>
{
    [Header("References")]
    public Canvas canvas;
    public RectTransform canvasRect;
    public Image crosshair;
    [SerializeField]
    private Image blackOverlay;
    [SerializeField]
    private Image radialIndicator;
    [SerializeField]
    private TextMeshProUGUI _topScreenText;
    [SerializeField]
    private RectTransform _topScreenTextBackground;
    public Text fpsLabel;
    public RectTransform cashSlotContainer;
    public RectTransform cashSlotUI;
    public RectTransform onlineBalanceSlotUI;
    public RectTransform managementSlotContainer;
    public ItemSlotUI managementSlotUI;
    public RectTransform HotbarContainer;
    public RectTransform SlotContainer;
    public ItemSlotUI discardSlot;
    public Image discardSlotFill;
    public TextMeshProUGUI selectedItemLabel;
    public RectTransform QuestEntryContainer;
    public TextMeshProUGUI QuestEntryTitle;
    public CrimeStatusUI CrimeStatusUI;
    public BalanceDisplay OnlineBalanceDisplay;
    public CrosshairText CrosshairText;
    public RectTransform UnreadMessagesPrompt;
    public Animation CashSlotHintAnim;
    public CanvasGroup CashSlotHintAnimCanvasGroup;
    [SerializeField]
    private ReticleController _reticleController;
    public StackSplitTutorial StackSplitTutorial;
    [Header("Settings")]
    public Gradient RedGreenGradient;
    private int _sampleSize;
    private List<float> _previousFPS;
    private Coroutine blackOverlayFade;
    private bool radialIndicatorSetThisFrame;
    public bool IsTopScreenTextActive => ((Component)_topScreenTextBackground).gameObject.activeSelf;

    protected override void Awake();
    protected override void Start();
    public void SetCrosshairVisible(bool vis);
    public void SetBlackOverlayVisible(bool vis, float fadeTime);
    private void Update();
    private void UpdateQuestEntryTitle();
    private void RefreshFPS();
    private float GetAverageFPS();
    protected virtual void LateUpdate();
    protected IEnumerator FadeBlackOverlay(bool visible, float fadeTime);
    public void ShowRadialIndicator(float fill);
    public void ShowTopScreenText(string t);
    public void HideTopScreenText();
    public void ShowFirearmReticle();
    public void HideFirearmReticle();
    public void SetFirearmReticle(float spreadAngle);
}