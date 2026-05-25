using System;
using UnityEngine;

/// <summary>
/// Core game-state singleton. All game logic lives here;
/// UI scripts read from this and call its public methods.
/// </summary>
public class NeuralIncGame : MonoBehaviour
{
    public static NeuralIncGame Instance { get; private set; }

    [Header("Tier Configs — drag 10 assets in order")]
    public ProducerTierConfig[] tierConfigs = new ProducerTierConfig[10];

    // ── Currencies ──────────────────────────────────────────────────────────
    public double Cycles                 { get; private set; }
    public double TotalHistoricalCycles  { get; private set; }
    public int    ResearchTokens         { get; private set; }

    // ── Tap ─────────────────────────────────────────────────────────────────
    public int    TapLevel               { get; private set; } = 1;
    public double TapValue               => 1.0 * TapLevel;
    public double TapNextLevelCost       => Math.Floor(NeuralIncSettings.TapUpgradeBaseCost
                                            * Math.Pow(NeuralIncSettings.TapUpgradeCostMult, TapLevel - 1));

    // ── Producers ───────────────────────────────────────────────────────────
    public int[] ProducerOwned           { get; private set; } = new int[10];

    // ── Alignment / Capacity ────────────────────────────────────────────────
    public float Alignment               { get; private set; } = 100f;
    public float Capacity                { get; private set; } = 0f;
    public bool  IsInDangerState         => (Capacity - Alignment) > NeuralIncSettings.DangerThreshold;

    // ── Events ──────────────────────────────────────────────────────────────
    public event Action<double, bool> OnTapped;            // cyclesEarned, isCritical
    public event Action<double>       OnCyclesChanged;
    public event Action<int>          OnResearchTokensChanged;
    public event Action<int, int>     OnProducerPurchased; // tierIndex, newOwned
    public event Action               OnDangerStateEntered;
    public event Action               OnMoralEventTriggered;
    public event Action<int>          OnPrestigeComplete;  // tokens earned

    // ── Private ─────────────────────────────────────────────────────────────
    private float _moralEventTimer;
    private bool  _wasDanger;

    // ════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        ProducerOwned = new int[10];
        _moralEventTimer = NeuralIncSettings.MoralEventCooldown;
        TryLoad();
    }

    void Update()
    {
        double cps = GetTotalCps();
        if (cps > 0) AddCycles(cps * Time.deltaTime);

        if (IsInDangerState)
        {
            _moralEventTimer -= Time.deltaTime;
            if (_moralEventTimer <= 0f)
            {
                _moralEventTimer = NeuralIncSettings.MoralEventCooldown;
                OnMoralEventTriggered?.Invoke();
            }
        }

        // Detect danger-state transition
        if (IsInDangerState && !_wasDanger)
        {
            _wasDanger = true;
            OnDangerStateEntered?.Invoke();
        }
        else if (!IsInDangerState)
        {
            _wasDanger = false;
        }
    }

    void OnApplicationPause(bool p) { if (p) Save(); }
    void OnApplicationQuit()        { Save(); }

    // ── Public API ──────────────────────────────────────────────────────────

    public double GetTotalCps()
    {
        double total = 0;
        for (int i = 0; i < tierConfigs.Length; i++)
            if (tierConfigs[i] != null)
                total += tierConfigs[i].GetTotalCps(ProducerOwned[i]);
        return total;
    }

    public void Tap()
    {
        bool   crit   = UnityEngine.Random.value < NeuralIncSettings.CriticalChance;
        double earned = TapValue * (crit ? NeuralIncSettings.CriticalMultiplier : 1.0);
        AddCycles(earned);
        OnTapped?.Invoke(earned, crit);
    }

    public bool CanAffordProducer(int i)
        => i >= 0 && i < 10 && tierConfigs[i] != null
           && Cycles >= tierConfigs[i].GetCost(ProducerOwned[i]);

    public bool BuyProducer(int i)
    {
        if (!CanAffordProducer(i)) return false;
        double cost = tierConfigs[i].GetCost(ProducerOwned[i]);
        Cycles -= cost;
        ProducerOwned[i]++;
        Capacity += 1f + i * NeuralIncSettings.CapacityPerTier;
        OnProducerPurchased?.Invoke(i, ProducerOwned[i]);
        OnCyclesChanged?.Invoke(Cycles);
        return true;
    }

    public bool BuyTapUpgrade()
    {
        if (Cycles < TapNextLevelCost) return false;
        Cycles -= TapNextLevelCost;
        TapLevel++;
        OnCyclesChanged?.Invoke(Cycles);
        return true;
    }

    /// <param name="safe">true = safe choice, false = risky choice</param>
    public void ResolveMoralEvent(bool safe)
    {
        if (safe)
        {
            Alignment = Mathf.Min(100f, Alignment + NeuralIncSettings.SafeAlignGain);
        }
        else
        {
            Alignment  = Mathf.Max(0f, Alignment  - NeuralIncSettings.RiskAlignLoss);
            Capacity  += NeuralIncSettings.RiskCapacityGain;
        }
        _moralEventTimer = NeuralIncSettings.MoralEventCooldown;
    }

    public int CalculatePrestigeTokens()
        => (int)Math.Floor(Math.Sqrt(TotalHistoricalCycles / NeuralIncSettings.PrestigeDivisor));

    public void ConfirmPrestige()
    {
        int tokens = CalculatePrestigeTokens();
        ResearchTokens += tokens;

        // Reset run
        Cycles                = 0;
        TotalHistoricalCycles = 0;
        for (int i = 0; i < 10; i++) ProducerOwned[i] = 0;
        TapLevel              = 1;
        Alignment             = 100f;
        Capacity              = 0f;
        _moralEventTimer      = NeuralIncSettings.MoralEventCooldown;
        _wasDanger            = false;

        OnPrestigeComplete?.Invoke(tokens);
        OnCyclesChanged?.Invoke(0);
        OnResearchTokensChanged?.Invoke(ResearchTokens);
        Save();
    }

    // ── Persistence ─────────────────────────────────────────────────────────

    void Save()  => SaveSystem.Save(this);

    void TryLoad()
    {
        var d = SaveSystem.Load();
        if (d == null) return;
        Cycles                = d.cycles;
        TotalHistoricalCycles = d.totalHistoricalCycles;
        ResearchTokens        = d.researchTokens;
        TapLevel              = Mathf.Max(1, d.tapLevel);
        Alignment             = d.alignment;
        Capacity              = d.capacity;
        if (d.producerOwned != null)
            for (int i = 0; i < Mathf.Min(d.producerOwned.Length, 10); i++)
                ProducerOwned[i] = d.producerOwned[i];
    }

    // ── Internal ────────────────────────────────────────────────────────────

    void AddCycles(double amount)
    {
        Cycles                += amount;
        TotalHistoricalCycles += amount;
        OnCyclesChanged?.Invoke(Cycles);
    }
}
