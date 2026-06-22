using UnityEngine;

static public class Vector3Extensions {
    static public Vector3 OnlyX(this Vector3 vec3) => new Vector3(vec3.x, 0f, 0f);
    static public Vector3 OnlyY(this Vector3 vec3) => new Vector3(0f, vec3.y, 0f);
    static public Vector3 OnlyZ(this Vector3 vec3) => new Vector3(0f, 0f, vec3.z);

    static public Vector3 WithX(this Vector3 vec3, float x) => new Vector3(x, vec3.y, vec3.z);
    static public Vector3 WithY(this Vector3 vec3, float y) => new Vector3(vec3.x, y, vec3.z);
    static public Vector3 WithZ(this Vector3 vec3, float z) => new Vector3(vec3.x, vec3.y, z);

    static public Vector3 FlatX(this Vector3 vec3) => new Vector3(0f, vec3.y, vec3.z);
    static public Vector3 FlatY(this Vector3 vec3) => new Vector3(vec3.x, 0f, vec3.z);
    static public Vector3 FlatZ(this Vector3 vec3) => new Vector3(vec3.x, vec3.y, 0f);

    static public Vector3 ShiftX(this Vector3 vec3, float shiftedX) => new Vector3(vec3.x + shiftedX, vec3.y, vec3.z);
    static public Vector3 ShiftY(this Vector3 vec3, float shiftedY) => new Vector3(vec3.x, vec3.y + shiftedY, vec3.z);
    static public Vector3 ShiftZ(this Vector3 vec3, float shiftedZ) => new Vector3(vec3.x, vec3.y, vec3.z + shiftedZ);

    static public bool IsZero(this Vector3 vec3) => Mathf.Approximately(vec3.sqrMagnitude, 0f);
    static public bool IsNotZero(this Vector3 vec3) => !IsZero(vec3);

    static public Vector3 Clamp(this Vector3 vec3, float min, float max) {
        float x = Mathf.Clamp(vec3.x, min, max);
        float y = Mathf.Clamp(vec3.y, min, max);
        float z = Mathf.Clamp(vec3.z, min, max);
        return new Vector3(x, y, z);
    }

    static public Vector3 Clamp(this Vector3 vec3) {
        float x = Mathf.Clamp01(vec3.x);
        float y = Mathf.Clamp01(vec3.y);
        float z = Mathf.Clamp01(vec3.z);
        return new Vector3(x, y, z);
    }

    static public Vector3 ClampX(this Vector3 vec3, float min, float max) {
        float x = Mathf.Clamp(vec3.x, min, max);
        return new Vector3(x, vec3.y, vec3.z);
    }

    static public Vector3 ClampX(this Vector3 vec3) {
        float x = Mathf.Clamp01(vec3.x);
        return new Vector3(x, vec3.y, vec3.z);
    }

    static public Vector3 ClampY(this Vector3 vec3, float min, float max) {
        float y = Mathf.Clamp(vec3.y, min, max);
        return new Vector3(vec3.x, y, vec3.z);
    }

    static public Vector3 ClampY(this Vector3 vec3) {
        float y = Mathf.Clamp01(vec3.y);
        return new Vector3(vec3.x, y, vec3.z);
    }

    static public Vector3 ClampZ(this Vector3 vec3, float min, float max) {
        float z = Mathf.Clamp(vec3.z, min, max);
        return new Vector3(vec3.x, vec3.y, z);
    }

    static public Vector3 ClampZ(this Vector3 vec3) {
        float z = Mathf.Clamp01(vec3.z);
        return new Vector3(vec3.x, vec3.y, z);
    }

    static public Vector3 ClampXY(this Vector3 vec3, float min, float max) {
        float x = Mathf.Clamp(vec3.x, min, max);
        float y = Mathf.Clamp(vec3.y, min, max);
        return new Vector3(x, y, vec3.z);
    }

    static public Vector3 ClampXY(this Vector3 vec3) {
        float x = Mathf.Clamp01(vec3.x);
        float y = Mathf.Clamp01(vec3.y);
        return new Vector3(x, y, vec3.z);
    }

    static public Vector3 ClampXZ(this Vector3 vec3, float min, float max) {
        float x = Mathf.Clamp(vec3.x, min, max);
        float z = Mathf.Clamp(vec3.z, min, max);
        return new Vector3(x, vec3.y, z);
    }

    static public Vector3 ClampXZ(this Vector3 vec3) {
        float x = Mathf.Clamp01(vec3.x);
        float z = Mathf.Clamp01(vec3.z);
        return new Vector3(x, vec3.y, z);
    }

    static public Vector3 ClampYZ(this Vector3 vec3, float min, float max) {
        float y = Mathf.Clamp(vec3.y, min, max);
        float z = Mathf.Clamp(vec3.z, min, max);
        return new Vector3(vec3.x, y, z);
    }

    static public Vector3 ClampYZ(this Vector3 vec3) {
        float y = Mathf.Clamp01(vec3.y);
        float z = Mathf.Clamp01(vec3.z);
        return new Vector3(vec3.x, y, z);
    }

    static public Vector3 ClampIfLessThan(this Vector3 vec, float minValue, float clampedValue) {
        float calibratedX = (vec.x < minValue && vec.x > -minValue) ? clampedValue : vec.x;
        float calibratedY = (vec.y < minValue && vec.y > -minValue) ? clampedValue : vec.y;
        float calibratedZ = (vec.z < minValue && vec.z > -minValue) ? clampedValue : vec.z;
        return new Vector3(calibratedX, calibratedY, calibratedZ);
    }

    static public Vector3 ClampIfMoreThan(this Vector3 vec, float maxValue, float clampedValue) {
        float calibratedX = (vec.x > maxValue && vec.x < -maxValue) ? clampedValue : vec.x;
        float calibratedY = (vec.y > maxValue && vec.y < -maxValue) ? clampedValue : vec.y;
        float calibratedZ = (vec.z > maxValue && vec.z < -maxValue) ? clampedValue : vec.z;
        return new Vector3(calibratedX, calibratedY, calibratedZ);
    }

    static public Vector3 DirectionTo(this Vector3 from, Vector3 to) => (to - from).normalized;
    static public Vector3 DirectionTo(this Vector3 from, Vector2 to) => (to - from.ToVec2()).normalized;

    static public float SqrDistanceTo(this Vector3 fromPosition, Vector3 toPosition) => (toPosition - fromPosition).sqrMagnitude;
    static public float DistanceTo(this Vector3 fromPosition, Vector3 toPosition) => (toPosition - fromPosition).magnitude;
}
