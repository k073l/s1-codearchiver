using ScheduleOne.DevUtilities;
using UnityEngine;

namespace ScheduleOne.NPCs.Relation;
public static class RelationshipCategoryExtensions
{
    private static readonly Color32 HostileColor;
    private static readonly Color32 UnfriendlyColor;
    private static readonly Color32 NeutralColor;
    private static readonly Color32 FriendlyColor;
    private static readonly Color32 LoyalColor;
    public static ERelationshipCategory GetCategory(float delta);
    public static string GetName(this ERelationshipCategory category, bool withColor = false);
    public static Color32 GetColor(this ERelationshipCategory category);
}