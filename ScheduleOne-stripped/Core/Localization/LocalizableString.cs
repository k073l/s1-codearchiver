using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.SmartFormat.PersistentVariables;

namespace ScheduleOne.Core.Localization;
[Serializable]
public class LocalizableString
{
    public enum EMode
    {
        NonLocalized,
        Localized
    }

    [SerializeField]
    private EMode _mode;
    [SerializeField]
    private string _nonLocalizedValue;
    [SerializeField]
    private LocalizedString _localizedValue;
    public string Value { get; }
    public EMode Mode => _mode;

    public void SetLocalizedString(LocalizedString localizedString);
    public void SetNonLocalizedString(string value);
    public void SetMode(EMode valueSource);
    public LocalizableString GetCopy();
}