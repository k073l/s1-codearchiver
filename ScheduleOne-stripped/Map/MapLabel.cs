using System;
using ScheduleOne.Core.Localization;
using UnityEngine;

namespace ScheduleOne.Map;
public class MapLabel : MonoBehaviour
{
    [SerializeField]
    private LocalizableString _text;
    [SerializeField]
    private Color _color;
    public string Text { get; set; }
    public Color Color { get; private set; }
    public Vector3 Position => ((Component)this).transform.position;

    public static event Action<MapLabel> OnLabelEnabled;
    public static event Action<MapLabel> OnLabelDisabled;
    public event Action<MapLabel> OnChanged;
    public void OnEnable();
    public void OnDisable();
    private void InvokeOnChanged();
}