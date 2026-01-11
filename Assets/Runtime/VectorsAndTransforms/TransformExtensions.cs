using UnityEngine;

static public class TransformExtensions {
    static public Vector2 ToVec2(this Transform transform) {
        return transform.position.ToVec2();
    }

    static public Vector2 ToVec2UseZForY(this Transform transform) {
        return transform.position.ToVec2UseZForY();
    }

    static public Vector3 OnlyX(this Transform transform) {
        return transform.position.OnlyX();
    }

    static public Vector3 OnlyY(this Transform transform) {
        return transform.position.OnlyY();
    }

    static public Vector3 OnlyZ(this Transform transform) {
        return transform.position.OnlyZ();
    }

    static public Vector3 WithX(this Transform transform, float x) {
        return transform.position.WithX(x);
    }

    static public Vector3 WithY(this Transform transform, float y) {
        return transform.position.WithY(y);
    }

    static public Vector3 WithZ(this Transform transform, float z) {
        return transform.position.WithZ(z);
    }

    static public Vector3 FlatX(this Transform transform) {
        return transform.position.FlatX();
    }

    static public Vector3 FlatY(this Transform transform) {
        return transform.position.FlatY();
    }

    static public Vector3 FlatZ(this Transform transform) {
        return transform.position.FlatZ();
    }

    static public Vector3 ShiftX(this Transform transform, float x) {
        return transform.position.ShiftX(x);
    }

    static public Vector3 ShiftY(this Transform transform, float y) {
        return transform.position.ShiftY(y);
    }

    static public Vector3 ShiftZ(this Transform transform, float z) {
        return transform.position.ShiftZ(z);
    }

    static public Vector3 Clamp(this Transform transform, float min, float max) {
        float x = Mathf.Clamp(transform.position.x, min, max);
        float y = Mathf.Clamp(transform.position.y, min, max);
        float z = Mathf.Clamp(transform.position.z, min, max);
        return new(x, y, z);
    }

    static public Vector3 Clamp(this Transform transform) {
        float x = Mathf.Clamp01(transform.position.x);
        float y = Mathf.Clamp01(transform.position.y);
        float z = Mathf.Clamp01(transform.position.z);
        return new(x, y, z);
    }

    static public Vector3 ClampX(this Transform transform, float min, float max) {
        return transform.position.ClampX(min, max);
    }

    static public Vector3 ClampX(this Transform transform) {
        return transform.position.ClampX();
    }

    static public Vector3 ClampY(this Transform transform, float min, float max) {
        return transform.position.ClampY(min, max);
    }

    static public Vector3 ClampY(this Transform transform) {
        return transform.position.ClampY();
    }

    static public Vector3 ClampZ(this Transform transform, float min, float max) {
        return transform.position.ClampZ(min, max);
    }

    static public Vector3 ClampZ(this Transform transform) {
        return transform.position.ClampZ();
    }

    static public Vector3 ClampXY(this Transform transform, float min, float max) {
        return transform.position.ClampXY(min, max);
    }

    static public Vector3 ClampXY(this Transform transform) {
        return transform.position.ClampXY();
    }

    static public Vector3 ClampXZ(this Transform transform, float min, float max) {
        return transform.position.ClampXZ(min, max);
    }

    static public Vector3 ClampXZ(this Transform transform) {
        return transform.position.ClampXZ();
    }

    static public Vector3 ClampYZ(this Transform transform, float min, float max) {
        return transform.position.ClampYZ(min, max);
    }

    static public Vector3 ClampYZ(this Transform transform) {
        return transform.position.ClampYZ();
    }

    static public Transform ResetLocalTransform(this Transform transform) {
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        return transform;
    }

    static public Vector3 DirectionTo(this Transform from, Transform to) {
        return from.position.DirectionTo(to.position);
    }

    static public Vector3 DirectionTo(this Transform from, Vector3 to) {
        return from.position.DirectionTo(to);
    }

    static public Vector3 DirectionTo(this Transform from, Vector2 to) {
        return from.position.DirectionTo(to);
    }

    static public float SqrDistanceTo(this Transform from, Transform to) {
        return from.position.SqrDistanceTo(to.position);
    }

    static public float SqrDistanceTo(this Transform from, Vector3 to) {
        return from.position.SqrDistanceTo(to);
    }

    static public float DistanceTo(this Transform from, Transform to) {
        return from.position.DistanceTo(to.position);
    }

    static public float DistanceTo(this Transform from, Vector3 to) {
        return from.position.DistanceTo(to);
    }
}
