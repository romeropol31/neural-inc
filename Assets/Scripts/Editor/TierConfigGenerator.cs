#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

/// <summary>
/// One-click generator for all 10 ProducerTierConfig ScriptableObjects.
/// Menu: NeuralInc ▸ Generate All Tier Configs
/// </summary>
public static class TierConfigGenerator
{
    [MenuItem("NeuralInc/Generate All Tier Configs")]
    static void GenerateAll()
    {
        string folder = "Assets/Resources/ScriptableObjects/Tiers";

        for (int i = 0; i < NeuralIncSettings.Tiers.Length; i++)
        {
            var t   = NeuralIncSettings.Tiers[i];
            var cfg = ScriptableObject.CreateInstance<ProducerTierConfig>();

            cfg.tierIndex           = i;
            cfg.tierName            = t.Name;
            cfg.baseCost            = t.BaseCost;
            cfg.costMultiplier      = NeuralIncSettings.ProducerCostMult;
            cfg.baseCpsPerOwned     = t.BaseCps;
            cfg.barAnimDuration     = t.BarDur;
            cfg.barPace             = t.Pace;
            cfg.capacityPerPurchase = 1f + i * NeuralIncSettings.CapacityPerTier;

            cfg.milestoneThresholds  = new int[]    { 10, 25, 50, 100, 200, 300, 400, 500 };
            cfg.milestoneMultipliers = new double[] {  2,  5, 10,  25,  50, 100, 200, 500 };

            string safeName = t.Name.Replace(" ", "_");
            string path     = $"{folder}/TierConfig_T{i + 1}_{safeName}.asset";
            AssetDatabase.CreateAsset(cfg, path);
            Debug.Log($"[TierGen] Created {path}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[TierGen] All 10 tier configs generated in " + folder);
    }
}
#endif
