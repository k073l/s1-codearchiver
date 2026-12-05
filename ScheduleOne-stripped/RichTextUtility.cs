using System;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ScheduleOne;
public static class RichTextUtility
{
    private const float MaxSize;
    private static readonly Regex HexWithoutHash;
    public static string ApplySize(this string text, float size, ERichTextSizeUnit unit = ERichTextSizeUnit.Points);
    public static string ApplyColor(this string text, Color color);
    public static string ApplyColor(this string text, string htmlColor);
    public static string ApplyItalic(this string text);
    public static string ApplyBold(this string text);
    public static string ApplyStyle(this string text, Color? color = null, float? size = null, ERichTextSizeUnit sizeUnit = ERichTextSizeUnit.Points, bool italic = false, bool bold = false);
}