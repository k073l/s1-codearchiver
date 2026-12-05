using System;
using System.Collections.Generic;
using System.Globalization;
using ScheduleOne.DevUtilities;
using ScheduleOne.Localization;
using ScheduleOne.Temperature;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ScheduleOne.UI;
public class UnitsUtility : PersistentSingleton<UnitsUtility>
{
    public enum ERoundingType
    {
        None,
        Nearest,
        Up,
        Down
    }

    private enum EUnit
    {
        Meters,
        Feet,
        KilometersPerHour,
        MilesPerHour,
        Celsius,
        Fahrenheit
    }

    private const string ValuePlaceholder;
    private const int MaxDecimalPoints;
    private const float FeetPerMeter;
    private const float KmhPerMeterPerSecond;
    private const float MphPerMeterPerSecond;
    [Header("Localization")]
    [SerializeField]
    private EnumLocalizedStringReferencer<EUnit> _unitsLocalized;
    private static Dictionary<EUnit, string> _unitStringCache;
    private static bool IsImperial { get; }

    protected override void Awake();
    protected override void OnDestroy();
    private void OnLocaleChanged(Locale locale);
    private void RebuildUnitStringCache();
    public static string FormatShortDistance(float meters, ERoundingType roundingType = ERoundingType.Nearest, int decimalPoints = 0);
    public static string FormatSpeed(float metersPerSecond, ERoundingType roundingType = ERoundingType.Nearest, int decimalPoints = 1);
    public static string FormatTemperature(float celsius, ERoundingType roundingType = ERoundingType.Nearest, int decimalPoints = 1);
    private static string Format(float value, EUnit unit, ERoundingType roundingType, int decimalPoints);
    private static float RoundValue(float value, ERoundingType roundingType, int decimalPoints);
    private static string GetUnitString(EUnit unit);
}