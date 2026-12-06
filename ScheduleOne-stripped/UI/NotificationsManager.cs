using System.Collections;
using System.Collections.Generic;
using ScheduleOne.Audio;
using ScheduleOne.DevUtilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI;
public class NotificationsManager : Singleton<NotificationsManager>
{
    private class Entry
    {
        public GameObject GameObject;
        public RectTransform Container;
        public TextMeshProUGUI Title;
        public TextMeshProUGUI Subtitle;
        public Image Icon;
        public Coroutine Routine;
    }

    public const int MAX_NOTIFICATIONS;
    private const float HIDDEN_X;
    private const float SHOWN_X;
    private const float SLIDE_TIME;
    private static readonly WaitForEndOfFrame waitForEndOfFrame;
    [Header("References")]
    public RectTransform EntryContainer;
    public AudioSourceController Sound;
    [Header("Prefab")]
    public GameObject NotificationPrefab;
    private readonly List<Entry> activeEntries;
    private readonly Stack<Entry> pool;
    public void SendNotification(string title, string subtitle, Sprite icon, float duration = 5f, bool playSound = true);
    private IEnumerator Routine(Entry entry, float duration);
    private Entry GetEntry();
    private Entry CreateEntry();
    private void Release(Entry entry);
    private static void SetX(RectTransform rect, float x);
}