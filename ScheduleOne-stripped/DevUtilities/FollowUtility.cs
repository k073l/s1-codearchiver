using UnityEngine;

namespace ScheduleOne.DevUtilities;
public static class FollowUtility
{
    public static Vector3 FollowMovingTarget(Vector3 current, Vector3 previousTarget, Vector3 target, float rate, float dt);
    public static Quaternion FollowMovingTarget(Quaternion current, Quaternion previousTarget, Quaternion target, float rate, float dt);
}