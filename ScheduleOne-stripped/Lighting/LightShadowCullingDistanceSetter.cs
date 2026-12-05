using UnityEngine;

namespace ScheduleOne.Lighting;
[RequireComponent(typeof(Light))]
public class LightShadowCullingDistanceSetter : MonoBehaviour
{
    private const int LayerCount;
    private static readonly string[] DefaultDistanceLayers;
    [Tooltip("Shadow culling distance for every layer without its own setting below. Default, Terrain and LOD always keep the default shadow distance.")]
    public float ShadowCullDistance;
    [Header("Per-layer distances")]
    public float TrashDistance;
    public float NPCDistance;
    public float VehicleDistance;
    public float GlassDistance;
    public float TransparentFXDistance;
    private Light _light;
    private void Awake();
    private void OnValidate();
    public void Apply();
    private void SetLayerDistance(float[] distances, string layerName, float distance);
}