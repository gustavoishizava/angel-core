namespace Angel.Core.ExtensionMethods;

public static class IntExtension
{
    public static bool IsPositive(this int value) => value > 0;
    public static bool IsFirstIndex(this int index) => index == 0;
}
