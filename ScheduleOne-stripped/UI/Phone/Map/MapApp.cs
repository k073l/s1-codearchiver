using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.Map;
using ScheduleOne.PlayerScripts;
using ScheduleOne.Variables;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI.Phone.Map;
public class MapApp : App<MapApp>
{
    private const float LabelScrollMin;
    private const float LabelScrollMax;
    [Header("Settings")]
    [SerializeField]
    private Sprite MainMapSprite;
    [SerializeField]
    private Sprite TutorialMapSprite;
    [SerializeField]
    private GameObject _labelPrefab;
    [Header("References")]
    [SerializeField]
    private RectTransform ContentRect;
    [SerializeField]
    private RectTransform _poiContainer;
    [SerializeField]
    private Scrollbar HorizontalScrollbar;
    [SerializeField]
    private Scrollbar VerticalScrollbar;
    [SerializeField]
    private Image BackgroundImage;
    [SerializeField]
    private CanvasGroup LabelGroup;
    [SerializeField]
    private RectTransform _labelContainer;
    [SerializeField]
    protected UIMapPanel _uiPanel;
    private bool _opened;
    private Dictionary<MapLabel, RectTransform> _labelMap;
    public bool SkipFocusPlayer { get; set; }
    public RectTransform PoIContainer => _poiContainer;

    protected override void Start();
    protected override void OnDestroy();
    public override void SetOpen(bool open);
    protected override void Update();
    public void FocusPosition(Vector2 anchoredPosition);
    public void SetupMapItem(GameObject gameObject);
    public void TeardownMapItem(GameObject gameObject);
    private void LabelEnabled(MapLabel label);
    private void LabelDisabled(MapLabel label);
    private void LabelChanged(MapLabel label);
    private RectTransform CreateLabel(MapLabel label);
    private void RefreshLabel(RectTransform labelRect, MapLabel label);
}