using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.ItemFramework;
using ScheduleOne.ObjectScripts;
using ScheduleOne.UI.Tooltips;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace ScheduleOne.UI.Stations;
public class DryingOperationUI : MonoBehaviour
{
    [Header("References")]
    public RectTransform Rect;
    public Image Icon;
    public TextMeshProUGUI QuantityLabel;
    public Button Button;
    public Tooltip Tooltip;
    [Header("Localization")]
    [SerializeField]
    private LocalizedString _timeUntilNextTierString;
    private float _dryMultiplier;
    public DryingOperation AssignedOperation { get; protected set; }
    public RectTransform Alignment { get; private set; }

    public void SetOperation(DryingOperation operation);
    public void SetAlignment(RectTransform alignment);
    public void RefreshQuantity();
    public void Start();
    public void SetDryRate(float dryMultiplier);
    public void UpdatePosition();
    private void Clicked();
}