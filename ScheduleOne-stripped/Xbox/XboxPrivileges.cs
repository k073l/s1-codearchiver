using System;
using System.Collections;
using Unity.XGamingRuntime;
using Unity.XGamingRuntime.Interop;
using UnityEngine;

namespace ScheduleOne.Xbox;
public static class XboxPrivileges
{
    public static bool Has(XUserHandle user, XUserPrivilege privilege, out XUserPrivilegeDenyReason reason);
    public static bool HasAll(XUserHandle user, params XUserPrivilege[] privileges);
    public static IEnumerator EnsureWithSystemUi(XUserHandle user, XUserPrivilege privilege, Action<bool> onResult);
    public static IEnumerator EnsureAllWithSystemUi(XUserHandle user, Action<bool> onResult, params XUserPrivilege[] privileges);
}