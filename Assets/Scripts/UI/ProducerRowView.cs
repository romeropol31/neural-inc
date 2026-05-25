// Requires: DOTween, TextMeshPro
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections;

/// <summary>
/// A single producer row. Spec: 84px height, 56px tile, 5px bar, Manrope + JetBrains Mono.
/// Production bar animates per-tier at its own pace/easing.
/// </summary>
public class ProducerRowView : MonoBehaviour
{
    [Header("Tile")]
    public Image           tileBackground;  // accent color fill + gloss overlay
    public CanvasGroup     tileCanvasGroup; // opacity 0.55 when locked

    [Header("Text")]
    public TextMeshProUGUI nameTxt;         // Manrope 15px 600
    public TextMeshProUGUI ownedBadgeTxt;   // Mono 12px 700
    public TextMeshProUGUI cpsTxt;          // Mono 12px 400 (currency color)
    public TextMeshProUGUI milestoneTxt;    // Mono 11px, reward color on active milestone
    public TextMeshProUGUI unlockHintTxt;   // replaces CPS line when locked

    [Header("Cost Pill")]
    public Image           costPillBg;
    public Image           costPillBorder;
    public TextMeshProUGUI costTxt;         // Mono 13px 500

    [Header("Production Bar")]
    public Image barFill;                   // 5px height, accent color, fillAmount 0–1
    public Image barTrack;                  // rgba(255,255,255,0.06)

    [Header("Left Accent Stripe")]
    public Image accentStripe;              // 4px wide, accent color

    private ProducerTierConfig _cfg;
    private int                _tierIndex;
    private NeuralIncGame      _game;
    private Coroutine          _barCoroutine;

    // ═════════════════════════════════════════════════════════════════════════

    public void Initialize(int tierIndex, ProducerTierConfig cfg)
    {
        _tierIndex = tierIndex;
        _cfg       = cfg;
        _game      = NeuralIncGame.Instance;

        Color accent = cfg.AccentColor;
        tileBackground.color = accent;
        accentStripe.color   = accent;
        barFill.color        = accent;

        nameTxt.text = cfg.tierName.ToUpper();

        RefreshAll();
        StartBarLoop();

        _game.OnProducerPurchased += (idx, _) =>
        {
            if (idx == _tierIndex) RefreshAll();
        };
    }

    // Called every frame by HUDView — only updates cost pill affordability
    public void RefreshAffordability(double cycles)
    {
        bool canAfford = cycles >= _cfg.GetCost(_game.ProducerOwned[_tierIndex]);
        ApplyCostPill(canAfford);
    }

    public void PlayPurchaseAnim()
    {
        transform.DOKill(false);
        transform.DOScale(1.06f, 0.14f).SetEase(Ease.OutBack)
            .OnComplete(() => transform.DOScale(1f, 0.14f).SetEase(Ease.OutQuad));
    }

    // ── Refresh ──────────────────────────────────────────────────────────────

    void RefreshAll()
    {
        int    owned     = _game.ProducerOwned[_tierIndex];
        bool   isLocked  = owned == 0 && _tierIndex > 0
                           && _game.ProducerOwned[_tierIndex - 1] < 10;
        double cost      = _cfg.GetCost(owned);
        double cps       = _cfg.GetTotalCps(owned);
        bool   canAfford = _game.Cycles >= cost;

        ownedBadgeTxt.text = owned.ToString();

        if (isLocked)
        {
            tileCanvasGroup.alpha      = 0.55f;
            nameTxt.color              = NeuralIncColors.Ink3;
            cpsTxt.gameObject.SetActive(false);
            milestoneTxt.gameObject.SetActive(false);
            unlockHintTxt.gameObject.SetActive(true);
            string prevName = _tierIndex > 0 ? _game.tierConfigs[_tierIndex - 1].tierName : "";
            unlockHintTxt.text = $"unlocks at {prevName} ×10";
        }
        else
        {
            tileCanvasGroup.alpha      = 1f;
            nameTxt.color              = NeuralIncColors.Ink;
            cpsTxt.gameObject.SetActive(true);
            milestoneTxt.gameObject.SetActive(true);
            unlockHintTxt.gameObject.SetActive(false);

            cpsTxt.text = owned > 0
                ? $"<color=#{ColorUtility.ToHtmlStringRGB(NeuralIncColors.Currency)}>+{NumberFormatter.Format(cps)}</color> / s"
                : "";

            int nextMs = _cfg.GetNextMilestone(owned);
            double curMult = _cfg.GetCurrentMultiplier(owned);
            milestoneTxt.text = nextMs > 0
                ? $"×{curMult:F0} · next ×{curMult * 2:F0} @{nextMs}"
                : $"×{curMult:F0} MAX";
        }

        ApplyCostPill(canAfford);
    }

    void ApplyCostPill(bool canAfford)
    {
        double cost = _cfg.GetCost(_game.ProducerOwned[_tierIndex]);
        costTxt.text  = NumberFormatter.FormatCost(cost, canAfford);
        costTxt.color = canAfford ? NeuralIncColors.Currency : NeuralIncColors.Ink3;

        costPillBg.color = canAfford
            ? NeuralIncColors.WithAlpha(NeuralIncColors.Currency, 0.10f)
            : Color.clear;
        costPillBorder.color = canAfford
            ? NeuralIncColors.WithAlpha(NeuralIncColors.Currency, 0.35f)
            : NeuralIncColors.Line2;
    }

    // ── Production bar loop ──────────────────────────────────────────────────

    void StartBarLoop()
    {
        if (_barCoroutine != null) StopCoroutine(_barCoroutine);
        _barCoroutine = StartCoroutine(BarLoop());
    }

    IEnumerator BarLoop()
    {
        while (true)
        {
            float dur     = _cfg.barAnimDuration;
            float elapsed = 0f;

            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                float t  = Mathf.Clamp01(elapsed / dur);
                barFill.fillAmount = EvaluatePace(t, _cfg.barPace);
                yield return null;
            }

            // Flash accent on completion
            barFill.color = _cfg.AccentColor * 1.5f;
            yield return new WaitForSeconds(0.08f);
            barFill.color = _cfg.AccentColor;
            barFill.fillAmount = 0f;
        }
    }

    static float EvaluatePace(float t, ProducerTierConfig.BarPace pace) => pace switch
    {
        ProducerTierConfig.BarPace.Tap     => Mathf.Floor(t * 36f) / 36f,
        ProducerTierConfig.BarPace.Jitter  => t < 0.8f
                                              ? Mathf.Lerp(0, 0.92f, t / 0.8f)
                                              : Mathf.Lerp(0.92f, 1f, (t - 0.8f) / 0.2f),
        ProducerTierConfig.BarPace.Steady  => t,
        ProducerTierConfig.BarPace.Pulse   => t < 0.5f
                                              ? Mathf.Lerp(0, 0.6f, t * 2f)
                                              : Mathf.Lerp(0.6f, 1f, (t - 0.5f) * 2f),
        ProducerTierConfig.BarPace.Flow    => t,
        ProducerTierConfig.BarPace.Deep    => Mathf.SmoothStep(0, 1, t),
        ProducerTierConfig.BarPace.Sun     => Mathf.SmoothStep(0, 1, t),
        ProducerTierConfig.BarPace.Orbit   => BezierY(t, 0.4f, 0f, 0.2f, 1f),
        ProducerTierConfig.BarPace.Quantum => t < 0.33f ? Mathf.Lerp(0, 0.28f, t / 0.33f)
                                           : t < 0.66f  ? Mathf.Lerp(0.28f, 0.72f, (t - 0.33f) / 0.33f)
                                           :               Mathf.Lerp(0.72f, 1f, (t - 0.66f) / 0.34f),
        ProducerTierConfig.BarPace.Breathe => Mathf.SmoothStep(0, 1, t),
        _                                  => t,
    };

    // Newton-Raphson cubic-bezier Y from T (x-axis)
    static float BezierY(float x, float p1x, float p1y, float p2x, float p2y)
    {
        float cx = 3 * p1x, bx = 3 * (p2x - p1x) - cx, ax = 1 - cx - bx;
        float cy = 3 * p1y, by = 3 * (p2y - p1y) - cy, ay = 1 - cy - by;
        float t = x;
        for (int i = 0; i < 5; i++)
        {
            float xEst = ((ax * t + bx) * t + cx) * t;
            float dx   = (3 * ax * t + 2 * bx) * t + cx;
            if (Mathf.Abs(dx) < 1e-6f) break;
            t -= (xEst - x) / dx;
        }
        return ((ay * t + by) * t + cy) * t;
    }

    void OnDestroy()
    {
        if (_barCoroutine != null) StopCoroutine(_barCoroutine);
    }
}
