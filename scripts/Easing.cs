using UnityEngine;

public static class Easing
{
    // t en [0,1]
    public static float EaseOutCubic(float t)
    {
        t = Mathf.Clamp01(t);
        t = 1f - Mathf.Pow(1f - t, 3f);
        return t;
    }
}
