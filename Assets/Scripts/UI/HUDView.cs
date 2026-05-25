// Requires: DOTween (free — import via Package Manager or Asset Store)
// Requires: TextMeshPro
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Root HUD controller. Wires all sub-views to NeuralIncGame events.
/// Assign all fields in the Inspector.
/// </summary>
public class HUDView : MonoBehaviour
{
    // ── Header ───────────────────────────────────────────────────────────────
    [Header("Header — Counter")]
    public TextMeshProUGUI cyclesText;   // Mono 36px 700
    public TextMeshProUGUI cpsText;      // Mono 12px 500, aqua

    [Header("Header — Token Pill")]
    public GameObject      tokenPill;   // hidden until first prestige
    public TextMeshProUGUI tokenText;   // Mono 11px 700

    [Header("Header — Alignment Bar")]
    public Image           alignBarFill;
    public TextMeshProUGUI alignPctText;

    [Header("Header — Capacity Bar")]
    public Image           capBarFill;
    public TextMeshProUGUI capPctText;

    // ── Danger state ─────────────────────────────────────────────────────────
    [Header("Danger Glow (2px inset panel)")]
    public Image screenEdgeGlow;        // set color to Danger, alpha animated

    // ── Producer list ────────────────────────────────────────────────────────
    [Header("Producers")]
    public Transform       producerListParent;
    public ProducerRowView rowPrefab;

    // ── Tap zone ─────────────────────────────────────────────────────────────
    [Header("Tap Button")]
    public TapButtonView   tapButton;

    [Header("Tap Upgrade Row")]
    public TapUpgradeRowView tapUpgradeRow;

    // ── Floating numbers ─────────────────────────────────────────────────────
    [Header("Floating Numbers")]
    public FloatingNumber  floatingNumberPrefab;
    public RectTransform   floatingNumbersRoot;

    // ── Overlays ─────────────────────────────────────────────────────────────
    [Header("Overlays")]
    public MoralEventView  moralEventView;
    public PrestigeView    prestigeView;
    public Button          prestigeOpenButton; // optional button to preview prestige

    // ─────────────────────────────────────────────────────────────────────────
    private ProducerRowView[] _rows;
    private NeuralIncGame     _game;
    private Sequence          _dangerSeq;

    // ═════════════════════════════════════════════════════════════════════════
    void Start()
    {
        _game = NeuralIncGame.Instance;

        BuildProducerList();

        tapButton.OnTapped         += HandleTap;
        tapUpgradeRow.OnBuyTap     += () => _game.BuyTapUpgrade();
        prestigeOpenButton?.onClick.AddListener(OpenPrestige);

        _game.OnCyclesChanged        += RefreshCounter;
        _game.OnResearchTokensChanged += RefreshTokens;
        _game.OnProducerPurchased    += OnProducerBought;
        _game.OnDangerStateEntered   += StartDangerGlow;
        _game.OnMoralEventTriggered  += () => moralEventView.Show();
        _game.OnPrestigeComplete     += tokens => prestigeView.Show(tokens);

        tokenPill.SetActive(_game.ResearchTokens > 0);
        screenEdgeGlow.gameObject.SetActive(false);

        RefreshAll();
    }

    void OnDestroy()
    {
        if (_game == null) return;
        _game.OnCyclesChanged         -= RefreshCounter;
        _game.OnResearchTokensChanged -= RefreshTokens;
        _game.OnProducerPurchased     -= OnProducerBought;
        _game.OnDangerStateEntered    -= StartDangerGlow;
    }

    void Update()
    {
        cpsText.text = NumberFormatter.FormatRate(_game.GetTotalCps());
        RefreshBars();
        foreach (var row in _rows)
            row.RefreshAffordability(_game.Cycles);
        tapUpgradeRow.Refresh(_game.TapLevel, _game.TapNextLevelCost, _game.TapValue, _game.Cycles);
    }

    // ── Event handlers ───────────────────────────────────────────────────────

    void HandleTap(Vector2 screenPos, bool isCritical)
    {
        // NeuralIncGame.Tap() fires OnCyclesChanged which calls RefreshCounter
        _game.Tap();

        // Spawn floating +N at tap position
        if (floatingNumberPrefab != null && floatingNumbersRoot != null)
        {
            double earned = _game.TapValue * (isCritical ? NeuralIncSettings.CriticalMultiplier : 1.0);
            var fn = Instantiate(floatingNumberPrefab, floatingNumbersRoot);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                floatingNumbersRoot, screenPos, null, out Vector2 local);
            fn.Play(local, earned, isCritical);
        }
    }

    void OnProducerBought(int tierIndex, int newOwned)
    {
        _rows[tierIndex].PlayPurchaseAnim();
        // Delta text briefly brightens — animate CPS text
        cpsText.DOColor(NeuralIncColors.Ink, 0.09f)
               .OnComplete(() => cpsText.color = NeuralIncColors.Currency);
    }

    // ── Refresh helpers ──────────────────────────────────────────────────────

    void RefreshAll()
    {
        RefreshCounter(_game.Cycles);
        RefreshTokens(_game.ResearchTokens);
        RefreshBars();
    }

    void RefreshCounter(double cycles) => cyclesText.text = NumberFormatter.Format(cycles);

    void RefreshTokens(int tokens)
    {
        if (tokens <= 0) return;
        tokenPill.SetActive(true);
        tokenText.text = tokens.ToString("N0");
    }

    void RefreshBars()
    {
        bool danger = _game.IsInDangerState;
        Color aColor = danger ? NeuralIncColors.Danger : NeuralIncColors.Currency;
        Color cColor = danger ? NeuralIncColors.Danger : NeuralIncColors.Ink4;

        alignBarFill.color  = aColor;
        alignBarFill.fillAmount = _game.Alignment / 100f;
        alignPctText.text   = $"{_game.Alignment:F0}%";

        capBarFill.color    = cColor;
        capBarFill.fillAmount = Mathf.Clamp01(_game.Capacity / 100f);
        capPctText.text     = $"{_game.Capacity:F0}%";
    }

    void StartDangerGlow()
    {
        _dangerSeq?.Kill();
        screenEdgeGlow.color = NeuralIncColors.WithAlpha(NeuralIncColors.Danger, 0.35f);
        screenEdgeGlow.gameObject.SetActive(true);
        // Pulses every 4 s as per spec
        _dangerSeq = DOTween.Sequence()
            .Append(screenEdgeGlow.DOFade(0.35f, 2f).SetEase(Ease.InOutSine))
            .Append(screenEdgeGlow.DOFade(0.05f, 2f).SetEase(Ease.InOutSine))
            .SetLoops(-1);
    }

    void OpenPrestige()
    {
        if (_game.CalculatePrestigeTokens() > 0)
            prestigeView.Show(_game.CalculatePrestigeTokens());
    }

    // ── Builder ──────────────────────────────────────────────────────────────

    void BuildProducerList()
    {
        _rows = new ProducerRowView[10];
        for (int i = 0; i < 10; i++)
        {
            var row = Instantiate(rowPrefab, producerListParent);
            row.Initialize(i, _game.tierConfigs[i]);
            _rows[i] = row;
        }
    }
}
