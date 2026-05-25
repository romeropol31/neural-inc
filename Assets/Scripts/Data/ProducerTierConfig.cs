using UnityEngine;
using System;

[CreateAssetMenu(menuName = "NeuralInc/Producer Tier Config", fileName = "TierConfig")]
public class ProducerTierConfig : ScriptableObject
{
    public enum BarPace { Tap, Jitter, Steady, Pulse, Flow, Deep, Sun, Orbit, Quantum, Breathe }

    [Header("Identity")]
    public int    tierIndex;        // 0–9
    public string tierName;
    [TextArea] public string description;
    public Sprite iconSprite;       // optional custom sprite; null = use glyph fallback

    [Header("Economics")]
    public double baseCost           = 10.0;
    public double costMultiplier     = 1.15;
    public double baseCpsPerOwned    = 0.1;
    public float  capacityPerPurchase = 1f;

    [Header("Production Bar")]
    public float   barAnimDuration   = 1.8f;
    public BarPace barPace           = BarPace.Steady;

    [Header("Milestones")]
    public int[]    milestoneThresholds  = { 10, 25, 50, 100, 200, 300, 400, 500 };
    public double[] milestoneMultipliers = {  2,  5, 10,  25,  50, 100, 200, 500 };

    // ── Computed helpers ─────────────────────────────────────────────────────

    public Color AccentColor => NeuralIncColors.TierAccents[Mathf.Clamp(tierIndex, 0, 9)];

    public double GetCost(int currentOwned)
        => Math.Floor(baseCost * Math.Pow(costMultiplier, currentOwned));

    public double GetTotalCps(int owned)
    {
        if (owned <= 0) return 0;
        double mult = GetCurrentMultiplier(owned);
        return baseCpsPerOwned * owned * mult;
    }

    public double GetCurrentMultiplier(int owned)
    {
        double mult = 1;
        for (int i = 0; i < milestoneThresholds.Length; i++)
        {
            if (owned >= milestoneThresholds[i]) mult = milestoneMultipliers[i];
            else break;
        }
        return mult;
    }

    public int GetNextMilestone(int owned)
    {
        foreach (int m in milestoneThresholds)
            if (owned < m) return m;
        return -1;
    }

    public bool UnlocksAt(int prevTierOwned, out int required)
    {
        // Tier N unlocks when you own ≥10 of tier N-1 (index 0 always unlocked)
        required = 10;
        return tierIndex == 0 || prevTierOwned >= required;
    }
}
