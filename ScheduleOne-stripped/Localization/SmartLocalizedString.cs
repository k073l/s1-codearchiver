using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ScheduleOne.ItemFramework;
using ScheduleOne.NPCs;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Localization;
[Serializable]
public class SmartLocalizedString
{
    [SerializeField]
    private LocalizedString _stringSource;
    private string _output;
    private bool _outputInitialized;
    private Dictionary<string, string> _replacements;
    private bool _caseSensitive;
    private bool _automaticNPCNameReplacement;
    private bool _automaticItemNameReplacement;
    private bool _automaticItemQuantityReplacement;
    public string Output { get; private set; }
    public LocalizedString Source => _stringSource;

    public event Action<string> OnOutputChanged;
    public SmartLocalizedString(LocalizedString source);
    public SmartLocalizedString();
    public void SetReplacement(string key, string value);
    public void SetCaseSensitivity(bool caseSensitive);
    public void SetSource(LocalizedString source);
    private void UpdateOutput();
    private string ApplyReplacements(string input);
    public static string ApplyNPCNameReplacement(string input);
    public static string ApplyItemNameReplacement(string input);
    public static string ApplyItemQuantityReplacement(string input);
}