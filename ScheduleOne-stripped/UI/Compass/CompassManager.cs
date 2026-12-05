using System;
using System.Collections;
using System.Collections.Generic;
using ScheduleOne.DevUtilities;
using ScheduleOne.GameTime;
using ScheduleOne.Law;
using ScheduleOne.Localization;
using ScheduleOne.PlayerScripts;
using TMPro;
using UnityEngine;

namespace ScheduleOne.UI.Compass;
public class CompassManager : Singleton<CompassManager>
{
    public class Notch
    {
        public RectTransform Rect;
    }

    public class Element
    {
        public bool LastState;
        private GameObject go;
        public bool Visible { get; set; }
        public RectTransform Rect { get; private set; }
        public TextMeshProUGUI DistanceLabel { get; private set; }
        public Transform TargetTransform { get; private set; }

        public Element(RectTransform rect, Transform transform);
        public void SetTarget(Transform transform);
    }

    public const int NOTCH_COUNT;
    public const float DISTANCE_LABEL_THRESHOLD;
    [Header("References")]
    public RectTransform Container;
    public RectTransform NotchUIContainer;
    public RectTransform ElementUIContainer;
    public Canvas Canvas;
    [SerializeField]
    private GameObject _sleepHint;
    [SerializeField]
    private SmartLocalizeStringEvent _sleepHintLabel;
    [SerializeField]
    private GameObject _curfewSoonWarning;
    [SerializeField]
    private GameObject _curfewActiveWarning;
    [SerializeField]
    private CanvasGroup _messagesCanvasGroup;
    [Header("Prefabs")]
    public GameObject DirectionIndicatorPrefab;
    public GameObject NotchPrefab;
    public GameObject ElementPrefab;
    [Header("Settings")]
    public bool CompassEnabled;
    public Vector2 ElementContentSize;
    public float CompassUIRange;
    public float FullAlphaRange;
    public float AngleDivisor;
    public float ClosedYPos;
    public float OpenYPos;
    private List<Vector3> notchPositions;
    private List<Notch> notches;
    private List<Element> elements;
    private Coroutine lerpContainerPositionCoroutine;
    private Transform cam => ((Component)PlayerSingleton<PlayerCamera>.Instance).transform;

    protected override void Awake();
    protected override void Start();
    private void LateUpdate();
    private bool ShouldMessageBeVisible();
    private void Update();
    private void UpdateCompassMessages();
    public void SetCompassEnabled(bool enabled);
    public void SetVisible(bool visible);
    private void UpdateNotches();
    private void UpdateElements();
    private void UpdateElement(Element element);
    public void GetCompassData(Vector3 worldPosition, out float xPos, out float alpha);
    public Element AddElement(Transform transform, RectTransform contentPrefab, bool visible = true);
    public void RemoveElement(Transform transform, bool alsoDestroyRect = true);
    public void RemoveElement(Element el, bool alsoDestroyRect = true);
}