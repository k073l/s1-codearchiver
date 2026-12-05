using System;
using System.Collections.Generic;
using System.Text;
using ScheduleOne.Economy;
using ScheduleOne.GameTime;
using ScheduleOne.ItemFramework;
using ScheduleOne.Map;
using ScheduleOne.Money;
using ScheduleOne.NPCs;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace ScheduleOne.Messaging;
public static class Arg
{
    public static class DeadDropLocation
    {
        public const EResolverType Type;
        public static ResolvableArg Create(DeadDrop deaddrop);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class DealMeetingLocation
    {
        public const EResolverType Type;
        public static ResolvableArg Create(DeliveryLocation location);
        public static ResolvableArg Create(string locationGuid);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class DealWindow
    {
        public const EResolverType Type;
        public static ResolvableArg Create(EDealWindow window);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class Item
    {
        public const EResolverType Type;
        public static ResolvableArg Create(string itemId, int quantity = 0);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class List
    {
        public enum EDisplayMode
        {
            None,
            NewLine,
            Comma
        }

        public const EResolverType Type;
        private const int ItemHeaderLength;
        public static ResolvableArg Create(EDisplayMode displayMode, params ResolvableArg[] args);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
        private static string GetSeparator(EDisplayMode displayMode);
        private static string GetLocaleListSeparator();
        private static T[] Slice<T>(T[] source, int start, int length);
    }

    public static class Literal
    {
        public const EResolverType Type;
        public static ResolvableArg Empty => Create(string.Empty);
        public static ResolvableArg NewLine => Create("\n");

        public static ResolvableArg Create(string text);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class LocalizedString
    {
        public const EResolverType Type;
        private const string GuidPrefix;
        private const int EntryIsKeyName;
        private const int EntryIsKeyId;
        public static ResolvableArg Create(LocalizedString localizedString);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class MapRegion
    {
        public const EResolverType Type;
        public static ResolvableArg Create(EMapRegion region);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class MoneyAmount
    {
        public enum EMoneyColor
        {
            None,
            Cash,
            OnlineBalance
        }

        public const EResolverType Type;
        public static ResolvableArg Create(float amount, EMoneyColor color = EMoneyColor.None);
        public static ResolvableArg Create(int amount, EMoneyColor color = EMoneyColor.None);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class NPCDialogue
    {
        public const EResolverType Type;
        public static ResolvableArg Create(NPC npc, string dialogueKey);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class PlayerText
    {
        public const EResolverType Type;
        public static ResolvableArg Create(EPlayerText playerText);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class Quantity
    {
        public const EResolverType Type;
        public static ResolvableArg Create(int quantity);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class SupplierMeetingLocation
    {
        public const EResolverType Type;
        public static ResolvableArg Create(SupplierLocation location);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class SupplierStashLocation
    {
        public const EResolverType Type;
        public static ResolvableArg Create(Supplier supplier);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class TimeDuration
    {
        public const EResolverType Type;
        public static ResolvableArg Create(int minuteSum);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    public static class TimeOfDay
    {
        public const EResolverType Type;
        public static ResolvableArg Create(int time24Hour, bool appendDesignator = true, bool hideTrailingZeros = false);
        internal static string Resolve(ResolverContext context, ResolvableArg arg);
    }

    private const string Unknown;
}