using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Localization;
[Serializable]
public class EnumLocalizedStringVariantsReferencer<T> : IEnumLocalizedStringReferencer where T : Enum
{
    [Serializable]
    private class EnumLocalizedStringVariants
    {
        public T EnumValue;
        public List<LocalizedString> StringReferences;
    }

    [SerializeField]
    private List<EnumLocalizedStringVariants> _enumStringReferences;
    public int GetVariantCount(T enumValue);
    public LocalizedString GetLocalizedString(T enumValue, int index);
    public LocalizedString GetRandomLocalizedString(T enumValue);
    public string GetString(T enumValue, int index);
    public string GetRandomString(T enumValue);
    private EnumLocalizedStringVariants FindEntry(T enumValue);
    private EnumLocalizedStringVariants GetEntry(T enumValue);
    public bool EnsureAllEnumValuesHaveValidReferences();
    public bool EnsureAllEnumValuesHaveValidReferencesExcept(params T[] valuesToIgnore);
}