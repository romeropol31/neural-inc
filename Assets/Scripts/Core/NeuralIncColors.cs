using UnityEngine;

public static class NeuralIncColors
{
    public static readonly Color Bg       = Hex("0B0D14");
    public static readonly Color Bg2      = Hex("11141D");
    public static readonly Color Bg3      = Hex("181C28");
    public static readonly Color Line     = Hex("232838");
    public static readonly Color Line2    = Hex("2E3447");
    public static readonly Color Ink      = Hex("E7E9F2");
    public static readonly Color Ink2     = Hex("A8ADC2");
    public static readonly Color Ink3     = Hex("6C7187");
    public static readonly Color Ink4     = Hex("474B5E");
    public static readonly Color Brand    = Hex("7B6CFF");
    public static readonly Color Brand2   = Hex("5A4BD9");
    public static readonly Color Currency = Hex("4ED4C8");
    public static readonly Color Reward   = Hex("F2C257");
    public static readonly Color Danger   = Hex("E84A5F");

    // Producer tier accent palette — follows narrative arc warm→industrial→planetary→exotic
    public static readonly Color[] TierAccents =
    {
        Hex("D97757"), // T1  Raspberry Pi     — warm terracotta
        Hex("E07A99"), // T2  PC Gaming        — restrained RGB rose
        Hex("C7A969"), // T3  University       — academic amber
        Hex("5A8FB3"), // T4  GPU Farm         — industrial blue
        Hex("4A9EA8"), // T5  Data Center      — steel cyan
        Hex("3E8B82"), // T6  Supercomputer    — deep teal
        Hex("B4C45A"), // T7  Solar Farm       — sun-on-grid
        Hex("7AB8D9"), // T8  Satellite        — ice/orbit
        Hex("B86FD9"), // T9  Quantum Brains   — exotic magenta
        Hex("D8D5F0"), // T10 Conscious Cloud  — pale lavender
    };

    static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString("#" + h, out Color c);
        return c;
    }

    public static Color WithAlpha(Color c, float a) => new Color(c.r, c.g, c.b, a);
}
