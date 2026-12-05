using System;
using System.Collections.Generic;
using ScheduleOne.Localization;
using UnityEngine;

namespace ScheduleOne;
public static class StringUtilities
{
    public static string ApplyRichTextColor(string text, Color color);
    public static string WithReplacement(this string text, string placeholder, string value);
    public static string WithReplacements(this string text, params (string placeholder, string value)[] replacements);
}