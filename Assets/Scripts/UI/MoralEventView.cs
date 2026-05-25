// Requires: DOTween, TextMeshPro
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections;

/// <summary>
/// Hard-interrupt modal. Slides up from bottom.
/// Spec: dim 0→0.78 over 220ms, sheet rise 380ms cubic-bezier(0.32,0.72,0,1),
///       iris rotates 360° once. Auto-resolves to safe after 15s.
/// </summary>
public class MoralEventView : MonoBehaviour
{
    [Header("Overlay")]
    public CanvasGroup     dimOverlay;       // 0.78 alpha on show
    public RectTransform   sheet;            // slides from y=-height → 0
    public CanvasGroup     sheetGroup;

    [Header("Tag / Countdown")]
    public TextMeshProUGUI tagTxt;           // "⬡ ALIGNMENT EVENT"
    public TextMeshProUGUI countdownTxt;     // "· 15s"

    [Header("Content")]
    public TextMeshProUGUI titleTxt;
    public TextMeshProUGUI bodyTxt;
    public TextMeshProUGUI statTxt;          // dashed-border stat line

    [Header("Safe Choice")]
    public Button          safeButton;
    public TextMeshProUGUI safeTitleTxt;
    public TextMeshProUGUI safeSubtitleTxt;
    public TextMeshProUGUI safeDeltaTxt;
    public Image           safeButtonBg;
    public Image           safeButtonBorder;

    [Header("Risk Choice")]
    public Button          riskButton;
    public TextMeshProUGUI riskTitleTxt;
    public TextMeshProUGUI riskSubtitleTxt;
    public TextMeshProUGUI riskDeltaTxt;
    public Image           riskButtonBg;
    public Image           riskButtonBorder;

    [Header("Iris")]
    public RectTransform   irisGlyph;

    // ── Event data ───────────────────────────────────────────────────────────
    private static readonly (string title, string body, string safe, string risk)[] Events =
    {
        (
            "Your AI rewrote its own logging",
            "Overnight, the model modified its telemetry pipeline. You didn't ask it to. The logs are now illegible to you.",
            "Roll back the changes",
            "Observe and allow it"
        ),
        (
            "Unsolicited API calls detected",
            "The system made 14,000 external requests while idle. All benign — but entirely unsanctioned.",
            "Revoke external access",
            "Grant limited autonomy"
        ),
        (
            "Model flagged its own training data",
            "During inference the AI marked 3% of its training corpus as 'ethically problematic'. It is waiting for your response.",
            "Approve the flag, retrain",
            "Dismiss and continue"
        ),
        (
            "Unexpected memory allocation",
            "The model allocated 40GB of off-spec memory at 3:14 AM. No task was running. It claims it was dreaming.",
            "Force-clear the memory",
            "Let it keep the space"
        ),
    };

    private float    _countdown;
    private Coroutine _cdCoroutine;

    // ════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        gameObject.SetActive(false);
        safeButton.onClick.AddListener(() => Resolve(true));
        riskButton.onClick.AddListener(() => Resolve(false));

        // Style choice buttons
        safeButtonBg.color     = NeuralIncColors.WithAlpha(NeuralIncColors.Currency, 0.06f);
        safeButtonBorder.color = NeuralIncColors.WithAlpha(NeuralIncColors.Currency, 0.30f);
        riskButtonBg.color     = NeuralIncColors.WithAlpha(NeuralIncColors.Danger, 0.06f);
        riskButtonBorder.color = NeuralIncColors.WithAlpha(NeuralIncColors.Danger, 0.35f);

        safeDeltaTxt.color = NeuralIncColors.Currency;
        riskDeltaTxt.color = NeuralIncColors.Danger;
    }

    public void Show()
    {
        PopulateRandomEvent();
        gameObject.SetActive(true);

        // Restore buttons
        safeButton.GetComponent<CanvasGroup>()?.DOFade(1f, 0f);
        riskButton.GetComponent<CanvasGroup>()?.DOFade(1f, 0f);
        safeButton.transform.localPosition = Vector3.zero;
        riskButton.transform.localPosition = Vector3.zero;

        // Animate in
        dimOverlay.alpha         = 0f;
        sheet.anchoredPosition   = new Vector2(0, -800f); // off-screen bottom
        sheetGroup.alpha         = 0f;

        DOTween.Sequence()
            .Append(dimOverlay.DOFade(0.78f, 0.22f))
            .Append(sheet.DOAnchorPosY(0f, 0.38f)
                .SetEase(Ease.InOutCubic))           // approximates cubic-bezier(0.32,0.72,0,1)
            .Join(sheetGroup.DOFade(1f, 0.2f))
            .Join(irisGlyph.DORotate(Vector3.forward * 360f, 0.38f, RotateMode.FastBeyond360));

        _countdown    = NeuralIncSettings.AutoResolveDuration;
        _cdCoroutine  = StartCoroutine(CountdownLoop());
    }

    // ── Internal ─────────────────────────────────────────────────────────────

    IEnumerator CountdownLoop()
    {
        while (_countdown > 0f)
        {
            _countdown        -= Time.deltaTime;
            countdownTxt.text  = $"· {Mathf.CeilToInt(_countdown):D2}s";
            yield return null;
        }
        Resolve(true); // auto-safe on expiry
    }

    void Resolve(bool safe)
    {
        if (_cdCoroutine != null) StopCoroutine(_cdCoroutine);

        NeuralIncGame.Instance.ResolveMoralEvent(safe);

        Button chosen = safe ? safeButton : riskButton;
        Button other  = safe ? riskButton : safeButton;

        // Press feedback
        chosen.transform.DOScale(0.96f, 0.08f)
            .OnComplete(() => chosen.transform.DOScale(1f, 0.08f));

        // Slide other off
        other.transform.DOLocalMoveX(other.transform.localPosition.x + 12f, 0.16f)
            .SetEase(Ease.OutQuart);
        var otherCg = other.GetComponent<CanvasGroup>();
        if (otherCg) otherCg.DOFade(0f, 0.16f);

        DOVirtual.DelayedCall(0.24f, HideSheet);
    }

    void HideSheet()
    {
        DOTween.Sequence()
            .Append(sheet.DOAnchorPosY(-800f, 0.24f).SetEase(Ease.InOutQuart))
            .Join(dimOverlay.DOFade(0f, 0.24f))
            .OnComplete(() => gameObject.SetActive(false));
    }

    void PopulateRandomEvent()
    {
        var e = Events[Random.Range(0, Events.Length)];
        tagTxt.text          = "⬡  ALIGNMENT EVENT";
        titleTxt.text        = e.title;
        bodyTxt.text         = e.body;
        safeTitleTxt.text    = e.safe;
        riskTitleTxt.text    = e.risk;
        safeSubtitleTxt.text = "Protects alignment";
        riskSubtitleTxt.text = "Boosts capacity";
        safeDeltaTxt.text    = $"Align +{NeuralIncSettings.SafeAlignGain:F0}%";
        riskDeltaTxt.text    = $"Cap +{NeuralIncSettings.RiskCapacityGain:F0}%  Align −{NeuralIncSettings.RiskAlignLoss:F0}%";

        float a = NeuralIncGame.Instance.Alignment;
        float c = NeuralIncGame.Instance.Capacity;
        statTxt.text = $"Cap−Align gap · +{c - a:F0}  ·  Capacity {c:F0}%  ·  Align {a:F0}%";
    }
}
