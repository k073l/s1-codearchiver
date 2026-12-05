using ScheduleOne.DevUtilities;
using UnityEngine;

namespace ScheduleOne.Messaging;
public static class PlayerTextExtensions
{
    public static string GetLocalizedString(this EPlayerText text, int variantIndex = -1);
}