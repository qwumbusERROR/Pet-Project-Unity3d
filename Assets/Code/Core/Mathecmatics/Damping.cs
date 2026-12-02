using UnityEngine;

public static class Damping
{
    public static float Exp(float current, float target, float rate, float dt)
    {
        if (dt <= 0f) return current;
        if (rate <= 0f || float.IsPositiveInfinity(rate)) return target;

        float koef = 1f - Mathf.Exp(-rate * dt);
        return current + (target - current) * koef;
    }

    public static Vector2 Exp(Vector2 current, Vector2 target, float rate, float dt, float snapSqrThreshold = 1e-6f)
    {
        if (dt <= 0f) return current;
        if (rate <= 0f || float.IsPositiveInfinity(rate)) return target;

        float koef = 1f - Mathf.Exp(-rate * dt);
        Vector2 next = current + (target - current) * koef;

        return (next - target).sqrMagnitude <= snapSqrThreshold ? target : next;
    }
}
