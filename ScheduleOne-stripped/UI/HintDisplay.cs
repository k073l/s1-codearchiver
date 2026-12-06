using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.State;
using ScheduleOne.UI.Input;
using ScheduleOne.UI.Phone;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ScheduleOne.UI;
public class HintDisplay : Singleton<HintDisplay>
{
    private class LegacyHint
    {
        public string StandardText;
        public string GamepadText;
        public float Duration;
        public LegacyHint(string text, float duration, string gamepadText = null);
    }

    private const float FadeTime;
    private static readonly Vector2 Offset;
    private static readonly Color32 BlueTextColor;
    private static readonly Color32 RedTextColor;
    private static readonly Color32 GreenTextColor;
    [Header("References")]
    public RectTransform Container;
    public TextMeshProUGUI Label;
    public CanvasGroup Group;
    public Animation FlashAnim;
    public InputActionReference DismissAction;
    public InputPromptObj InputPromptObj;
    private Coroutine _autoCloseRoutine;
    private Coroutine _fadeRoutine;
    private List<LegacyHint> _hintQueue;
    private float _timeSinceOpened;
    private LegacyHint _currentHint;
    public bool IsOpen { get; protected set; }

    protected override void Start();
    protected override void OnDestroy();
    public void ShowHintForDuration(string text, float duration = 15f, string alternateText = null);
    public void ShowHint(string text, float autoCloseTime = 0f, string alternateText = null);
    [Obsolete]
    public void QueueHint(string message, float time);
    public void DismissCurrentHint();
    public void Update();
    private void ShowOrQueueHint(string text, float autoCloseTime, string alternateText = null);
    private void SetHint(LegacyHint hint);
    private void SetAlpha(float alpha);
    private string ProcessText(string text);
    private string GetHintTextForCurrentDevice();
    private void HandleInputDeviceChanged(GameInput.InputDeviceType newDevice);
}