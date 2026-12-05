using UnityEngine;
using UnityEngine.Rendering;

namespace ScheduleOne.Instancing;
[CreateAssetMenu(fileName = "InstanceObjectData", menuName = "ScheduleOne/Instancing/Instanced Object Data", order = 1)]
public class InstanceObjectData : ScriptableObject
{
    public string Id;
    public Mesh Mesh;
    public Material Material;
    public int TextureResolution;
    public int InstanceCount;
    public Vector3 PositionOffset;
    public Vector2Int MinMaxLodDistance;
    public Texture2D PositionData;
    public Texture2D RotationData;
    public bool RenderOutOfFrustum;
    [Header("Shadows")]
    [Tooltip("Passed straight to the indirect draw. Off = skipped entirely when rendering shadow maps. ShadowsOnly = casts shadows but isn't drawn.")]
    public ShadowCastingMode CastShadows;
    [Tooltip("Whether the instances receive shadows from other objects.")]
    public bool ReceiveShadows;
}