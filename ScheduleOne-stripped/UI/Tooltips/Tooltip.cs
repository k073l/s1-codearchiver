using System;
using ScheduleOne.Core.Localization;
using ScheduleOne.DevUtilities;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI.Tooltips;
public class Tooltip : MonoBehaviour
{
    public enum ETooltipAlignment
    {
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight,
        Middle,
        TopMiddle,
        BottomMiddle
    }

    [SerializeField]
    protected LocalizableString _localizedText;
    [Header("Position")]
    [Tooltip("Which point of the tooltip box sits on the label position. TopLeft means the box extends right and down from it.")]
    [SerializeField]
    protected ETooltipAlignment alignment;
    [SerializeField]
    protected Vector2 labelOffset;
    [SerializeField]
    protected RectTransform LabelOriginRect;
    [SerializeField]
    [Obsolete]
    [TextArea(3, 10)]
    private string text;
    public string Text { get; set; }
    public bool IsWorldspace { get; private set; }
    public ETooltipAlignment Alignment => alignment;
    public Vector3 LabelPosition { get; }

    protected virtual void Awake();
}