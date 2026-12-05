using System;
using System.Collections;
using System.Collections.Generic;
using ScheduleOne.Audio;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.ItemFramework;
using ScheduleOne.Levelling;
using ScheduleOne.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI;
public class RankUpCanvas : MonoBehaviour, ISleepEvent
{
    public Animation OpenCloseAnim;
    public Animation RankUpAnim;
    public TextMeshProUGUI OldRankLabel;
    public TextMeshProUGUI NewRankLabel;
    public Canvas Canvas;
    public UIScreen UIScreen;
    public UIPanel LevelUpPanel;
    public GameObject UnlockedItemsContainer;
    public CanvasGroup UnlockedItemsCanvasGroup;
    public RectTransform[] UnlockedItems;
    public TextMeshProUGUI ExtraUnlocksLabel;
    [SerializeField]
    private SmartLocalizeStringEvent _extraUnlocksLocalizer;
    public AudioSourceController SoundEffect;
    public Slider ProgressSlider;
    [SerializeField]
    private SmartLocalizeStringEvent _progressLocalizer;
    public AudioSourceController BlipSound;
    public AudioSourceController ClickSound;
    [SerializeField]
    private SmartLocalizeStringEvent _sprayPaintLocalizer;
    [SerializeField]
    private ItemDefinition _sprayPaintItemDefinition;
    private Coroutine coroutine;
    private List<Tuple<FullRank, FullRank>> queuedRankUps;
    public bool IsInProgress { get; private set; }
    public int EventOrder { get; private set; } = 2;

    public void Start();
    public void StartEvent();
    public void EndEvent();
    public void RankUp(FullRank oldRank, FullRank newRank);
    private void PlayRankupAnimation(FullRank oldRank, FullRank newRank, bool playSound);
}