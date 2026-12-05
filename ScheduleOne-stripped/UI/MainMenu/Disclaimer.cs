using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace ScheduleOne.UI.MainMenu;
public class Disclaimer : MonoBehaviour
{
    private const float Duration;
    [SerializeField]
    private CanvasGroup _mainCanvasGroup;
    [SerializeField]
    private CanvasGroup _textCanvasGroup;
    [SerializeField]
    private GameObject _xboxDisclaimer;
    public UnityEvent OnClose;
    public static bool Shown { get; private set; }

    private void Awake();
    private void Fade();
}