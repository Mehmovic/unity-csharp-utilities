using UnityEngine;

static public class Vector2Extensions {
    static public Vector2 OnlyX(this Vector2 vec2) => new Vector2(vec2.x, 0f);
    static public Vector2 OnlyY(this Vector2 vec2) => new Vector2(0f, vec2.y);

    static public Vector2 WithX(this Vector2 vec2, float x) => new Vector2(x, vec2.y);
    static public Vector2 WithY(this Vector2 vec2, float y) => new Vector2(vec2.x, y);

    static public Vector2 FlatX(this Vector2 vec2) => new Vector2(0f, vec2.y);
    static public Vector2 FlatY(this Vector2 vec2) => new Vector2(vec2.x, 0f);

    static public Vector2 ShiftX(this Vector2 vec2, float shiftedX) => new Vector2(vec2.x + shiftedX, vec2.y);
    static public Vector2 ShiftY(this Vector2 vec2, float shiftedY) => new Vector2(vec2.x, vec2.y + shiftedY);

    static public bool IsZero(this Vector2 vec2) => Mathf.Approximately(vec2.sqrMagnitude, 0f);
    static public bool IsNotZero(this Vector2 vec2) => !IsZero(vec2);

    static public Vector2 Clamp(this Vector2 vec2, float min, float max) {
        float x = Mathf.Clamp(vec2.x, min, max);
        float y = Mathf.Clamp(vec2.y, min, max);
        return new Vector2(x, y);
    }

    static public Vector2 Clamp(this Vector2 vec2) {
        float x = Mathf.Clamp01(vec2.x);
        float y = Mathf.Clamp01(vec2.y);
        return new Vector2(x, y);
    }

    static public Vector2 ClampX(this Vector2 vec2, float min, float max) {
        float x = Mathf.Clamp(vec2.x, min, max);
        return new Vector2(x, vec2.y);
    }

    static public Vector2 ClampX(this Vector2 vec2) {
        float x = Mathf.Clamp01(vec2.x);
        return new Vector2(x, vec2.y);
    }

    static public Vector2 ClampY(this Vector2 vec2, float min, float max) {
        float y = Mathf.Clamp(vec2.y, min, max);
        return new Vector2(vec2.x, y);
    }

    static public Vector2 ClampY(this Vector2 vec2) {
        float y = Mathf.Clamp01(vec2.y);
        return new Vector2(vec2.x, y);
    }

    static public Vector2 ClampLessThan(this Vector2 vec, float minValue, float clampedValue) {
        float calibratedX = (vec.x < minValue && vec.x > -minValue) ? clampedValue : vec.x;
        float calibratedY = (vec.y < minValue && vec.y > -minValue) ? clampedValue : vec.y;
        return new Vector2(calibratedX, calibratedY);
    }

    static public Vector2 ClampMoreThan(this Vector2 vec, float maxValue, float clampedValue) {
        float calibratedX = (vec.x > maxValue && vec.x < -maxValue) ? clampedValue : vec.x;
        float calibratedY = (vec.y > maxValue && vec.y < -maxValue) ? clampedValue : vec.y;
        return new Vector2(calibratedX, calibratedY);
    }

    static public Vector3 DirectionTo(this Vector2 from, Vector2 to) => (to - from).normalized;
    
    static public float SqrDistanceTo(this Vector2 fromPosition, Vector2 toPosition) => (toPosition - fromPosition).sqrMagnitude;
    static public float DistanceTo(this Vector2 fromPosition, Vector2 toPosition) => (toPosition - fromPosition).magnitude;
}
