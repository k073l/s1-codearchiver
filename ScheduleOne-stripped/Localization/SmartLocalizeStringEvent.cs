using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace ScheduleOne.Localization;
[AddComponentMenu("Localization/Smart Localize String Event")]
public class SmartLocalizeStringEvent : LocalizeStringEvent
{
    [Serializable]
    public class Replacement
    {
        [Tooltip("The placeholder to replace, e.g. {Name}. The braces are optional.")]
        public string Placeholder;
        public string Value;
    }

    [SerializeField]
    private List<Replacement> _replacements;
    [Tooltip("Whether placeholders must match the case used in the string (e.g. {Name} vs {name}).")]
    [SerializeField]
    private bool _caseSensitive;
    private Dictionary<string, string> _lookup;
    public string SourceText { get; private set; }
    public string Output { get; private set; }
    public bool CaseSensitive { get; set; }

    public void SetReplacement(string placeholder, string value);
    public void SetReplacements(params (string placeholder, string value)[] replacements);
    public bool RemoveReplacement(string placeholder);
    public void ClearReplacements();
    public bool TryGetReplacement(string placeholder, out string value);
    public string ApplyReplacements(string text);
    protected override void UpdateString(string value);
    private void OnValidate();
    private bool SetReplacementWithoutRefresh(string placeholder, string value);
    private static string ValidatePlaceholder(string placeholder);
    private int IndexOf(string placeholder);
    private void OnReplacementsChanged();
    private Dictionary<string, string> GetLookup();
    public static string NormalizePlaceholder(string placeholder);
    public static string ApplyReplacements(string text, IReadOnlyDictionary<string, string> lookup);
}