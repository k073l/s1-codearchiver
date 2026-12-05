using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Localization;
[Serializable]
public class EnumLocalizedStringReferencer<T> : IEnumLocalizedStringReferencer where T : Enum
{
    [Serializable]
    private class EnumLocalizedStringReference<T>
        where T : Enum
    {
        public T EnumValue;
        public LocalizedString StringReference;
    }

    [SerializeField]
    private List<EnumLocalizedStringReference<T>> _enumStringReferences;
    public LocalizedString GetLocalizedString(T enumValue);
    public string GetString(T enumValue);
    private EnumLocalizedStringReference<T> GetReference(T enumValue);
    public bool EnsureAllEnumValuesHaveValidReferences();
    public bool EnsureAllEnumValuesHaveValidReferencesExcept(params T[] valuesToIgnore);
}