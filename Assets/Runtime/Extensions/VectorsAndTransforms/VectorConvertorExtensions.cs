using UnityEngine;

static public class VectorConvertorExtensions {
    static public Vector3 ToVec3(this Vector2 vec2) => new Vector3(vec2.x, vec2.y, 0f);
    static public Vector3 ToVec3(this Vector2 vec2, float z) => new Vector3(vec2.x, vec2.y, z);

    static public Vector3 ToVec3UseYForZ(this Vector2 vec2) => new Vector3(vec2.x, 0f, vec2.y);
    static public Vector3 ToVec3UseYForZ(this Vector2 vec2, float y) => new Vector3(vec2.x, y, vec2.y);

    static public Vector2 ToVec2(this Vector3 vec3) => new Vector2(vec3.x, vec3.y);
    static public Vector2 ToVec2UseZForY(this Vector3 vec3) => new Vector2(vec3.x, vec3.z);
}
