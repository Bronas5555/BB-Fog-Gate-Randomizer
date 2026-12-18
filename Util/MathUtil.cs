using System;

namespace BB_Fog_Gate_Randomizer.Util;

public class MathUtil
{
    public static float SCurveFunction(float min, float max, float x)
    {
        return (float)((max - min) / (1 + Math.Pow(Math.E, -10 * (x - 0.5)))) + min;
    }

    public static float Remap(float x, float inMin, float inMax, float outMin, float outMax)
    {
        return outMin + (x - inMin) * (outMax - outMin) / (inMax - inMin);
    }
}