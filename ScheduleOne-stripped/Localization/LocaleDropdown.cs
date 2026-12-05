using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace ScheduleOne.Localization;
public class LocaleDropdown : MonoBehaviour
{
    public Dropdown dropdown;
    private IEnumerator Start();
    private static void LocaleSelected(int index);
}