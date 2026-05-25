/// <summary>Shared number formatting. All UI scripts call this.</summary>
public static class NumberFormatter
{
    public static string Format(double n)
    {
        if (n < 1_000)             return n.ToString("F0");
        if (n < 1_000_000)         return (n / 1_000.0).ToString("F2") + "K";
        if (n < 1_000_000_000)     return (n / 1_000_000.0).ToString("F2") + "M";
        if (n < 1e12)              return (n / 1e9).ToString("F2") + "B";
        if (n < 1e15)              return (n / 1e12).ToString("F2") + "T";
        return (n / 1e15).ToString("F2") + "Q";
    }

    public static string FormatRate(double cps)  => $"▲ {Format(cps)} / s";
    public static string FormatCost(double cost, bool canAfford)
        => $"{(canAfford ? "▲" : "—")} {Format(cost)}";
}
