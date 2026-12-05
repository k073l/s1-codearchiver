using System;
using ScheduleOne.DevUtilities;
using ScheduleOne.Money;
using ScheduleOne.Persistence;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace ScheduleOne.UI.MainMenu;
public class SaveDisplay : MonoBehaviour
{
    [Header("References")]
    public RectTransform[] Slots;
    [SerializeField]
    private LocalizedString _today;
    [SerializeField]
    private LocalizedString _yesterday;
    [SerializeField]
    private LocalizedString _daysAgo;
    [SerializeField]
    private LocalizedString _yearsAgo;
    public void Awake();
    private void OnDestroy();
    private void SelectedLocaleChanged(Locale obj);
    public void Refresh();
    public void SetDisplayedSave(int index, SaveInfo info);
    private float RoundToDecimalPlaces(float value, int decimalPlaces);
    public static float ToSingle(double value);
    private string GetTimeLabel(int hours);
}