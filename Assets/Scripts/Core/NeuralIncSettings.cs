// Balance constants — adjust freely after playtesting.
// Spec values from NeuralInc UI Spec v5 / game brief.
public static class NeuralIncSettings
{
    // Tap
    public const float  CriticalChance        = 0.05f;       // 5 % of taps are critical
    public const double CriticalMultiplier    = 10.0;        // critical = ×10 base value

    // Tap upgrade
    public const double TapUpgradeBaseCost    = 50.0;
    public const double TapUpgradeCostMult    = 1.5;

    // Moral events
    public const float DangerThreshold        = 20f;   // Capacity − Alignment triggers events
    public const float MoralEventCooldown     = 30f;   // seconds between events
    public const float AutoResolveDuration    = 15f;   // auto-safe after 15 s

    // Prestige math: floor(sqrt(totalHistoricalCycles / PrestigeDivisor))
    public const double PrestigeDivisor       = 1_000_000.0;

    // Alignment changes per moral choice
    public const float SafeAlignGain          = 5f;
    public const float RiskAlignLoss          = 10f;
    public const float RiskCapacityGain       = 15f;

    // Producer cost multiplier per owned unit (AdVenture Capitalist style)
    public const double ProducerCostMult      = 1.15;

    // Capacity earned per producer purchased (scales with tier)
    public const float CapacityPerTier        = 0.5f;   // extra per tier index

    // Producer tiers: (display name, baseCost, baseCpsPerOwned, barDuration, barPace)
    public static readonly TierDef[] Tiers =
    {
        new("Raspberry Pi",      10,            0.1,          1.80f, ProducerTierConfig.BarPace.Tap),
        new("PC Gaming",         100,           0.5,          1.30f, ProducerTierConfig.BarPace.Jitter),
        new("University Server", 1_000,         4,            2.20f, ProducerTierConfig.BarPace.Steady),
        new("GPU Farm",          10_000,        30,           1.50f, ProducerTierConfig.BarPace.Pulse),
        new("Data Center",       100_000,       200,          1.60f, ProducerTierConfig.BarPace.Flow),
        new("Supercomputer",     1_000_000,     1_000,        2.40f, ProducerTierConfig.BarPace.Deep),
        new("Solar Farm",        10_000_000,    6_000,        2.80f, ProducerTierConfig.BarPace.Sun),
        new("Satellite Network", 1e8,           40_000,       3.00f, ProducerTierConfig.BarPace.Orbit),
        new("Quantum Brains",    1e9,           300_000,      0.90f, ProducerTierConfig.BarPace.Quantum),
        new("Conscious Cloud",   1e10,          2_500_000,    3.40f, ProducerTierConfig.BarPace.Breathe),
    };

    public readonly struct TierDef
    {
        public readonly string Name;
        public readonly double BaseCost;
        public readonly double BaseCps;
        public readonly float  BarDur;
        public readonly ProducerTierConfig.BarPace Pace;

        public TierDef(string n, double cost, double cps, float dur, ProducerTierConfig.BarPace pace)
        {
            Name = n; BaseCost = cost; BaseCps = cps; BarDur = dur; Pace = pace;
        }
    }
}
