using System.Collections.Generic;
using System.Linq;
using ScheduleOne.DevUtilities;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ScheduleOne.UI.Tooltips;
public class TooltipManager : Singleton<TooltipManager>
{
    private const float MaxTooltipWidth;
    private const float TooltipHorizontalPadding;
    [Header("References")]
    public Canvas Canvas;
    [SerializeField]
    private RectTransform anchor;
    [SerializeField]
    private TextMeshProUGUI tooltipLabel;
    private List<Canvas> canvases;
    private List<Canvas> sortedCanvases;
    private List<GraphicRaycaster> raycasters;
    private EventSystem eventSystem;
    private bool tooltipShownThisFrame;
    private bool _manuallyDeactivateTooltip;
    private PointerEventData pointerEventData;
    private List<RaycastResult> rayResults;
    protected override void Awake();
    private void ConfigureLabelWrapping();
    protected virtual void Update();
    protected virtual void LateUpdate();
    public void AddCanvas(Canvas canvas);
    private void CheckForTooltipHover();
    public void HideTooltip();
    public void ShowTooltip(string text, Vector2 position, bool worldspace, bool manuallyDeactivate = false, Tooltip.ETooltipAlignment alignment = Tooltip.ETooltipAlignment.TopLeft);
    private static Vector2 GetAlignmentPivot(Tooltip.ETooltipAlignment alignment);
}