//adress in unity : Assets > Scripts > Shared> Utilities
public static class Extensions
{
    public static float KeepInLimitation(this float value, float minValue, float maxValue)
    {
        if (value > maxValue)
            value = maxValue;
        if (value < minValue)
            value = minValue;
        return value;
    }
}