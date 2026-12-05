using System;
using System.Collections;
using ScheduleOne.DevUtilities;
using ScheduleOne.UI.Phone.Map;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ScheduleOne.Map;
public class POI : MonoBehaviour
{
    public enum TextShowMode
    {
        Off,
        Always,
        OnHover
    }

    public UnityEvent OnUICreated;
    [Header("Settings")]
    [SerializeField]
    private TextShowMode MainTextVisibility;
    [SerializeField]
    private string DefaultMainText;
    [SerializeField]
    private bool AutoUpdatePosition;
    [SerializeField]
    private bool Rotate;
    [SerializeField]
    private GameObject UIPrefab;
    private TextMeshProUGUI mainLabel;
    private Button button;
    private EventTrigger eventTrigger;
    private bool mainTextSet;
    public bool UISetup { get; protected set; }
    public string MainText { get; protected set; } = string.Empty;
    public RectTransform UI { get; protected set; }
    public RectTransform IconContainer { get; protected set; }
    public FontSetter FontSetter { get; protected set; }

    private void OnEnable();
    private void OnDisable();
    private void Update();
    public void SetMainText(string text);
    public virtual void UpdatePosition();
    public virtual void InitializeUI();
    protected virtual void HoverStart();
    protected virtual void HoverEnd();
    protected virtual void Clicked();
}