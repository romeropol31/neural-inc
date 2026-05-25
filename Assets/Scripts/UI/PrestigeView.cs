// Requires: DOTween, TextMeshPro
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// "Restart Model" prestige screen.
/// Spec: full-screen modal, token yield dominant (64px Mono gold),
///       eulogy framing, two-column consent — no "are you sure?" dialog.
///       Confirm sequence: 2.0s total, counter scrolls to 0, iris rotates 360°,
///       yield counts up over 1.2s easeOutExpo, haptic at apex.
/// </summary>
public class PrestigeView : MonoBehaviour
{
    [Header("Root")]
    public CanvasGroup screenGroup;

    [Header("Iris Hero")]
    public RectTransform irisHero;      // 96px, animated rotation on confirm

    [Header("Yield")]
    public TextMeshProUGUI yieldTxt;    // Mono 64px 700, gold, "+N"
    public TextMeshProUGUI eulogyTxt;   // Manrope 13px 400 italic, ink-2

    [Header("Run Summary")]
    public TextMeshProUGUI runSummaryTxt; // optional info line

    [Header("Consent Columns")]
    public TextMeshProUGUI goneColumnTxt;  // red items that reset
    public TextMeshProUGUI keptColumnTxt;  // aqua items that persist

    [Header("Buttons")]
    public Button confirmButton;        // brand bg, "Restart Model"
    public Button cancelButton;         // ghost, "Not yet"

    private int _pendingTokens;

    // ═════════════════════════════════════════════════════════════════════════
    void Awake()
    {
        gameObject.SetActive(false);
        confirmButton.onClick.AddListener(OnConfirm);
        cancelButton.onClick.AddListener(() =>
        {
            screenGroup.DOFade(0f, 0.25f)
                .OnComplete(() => gameObject.SetActive(false));
        });
    }

    public void Show(int tokens)
    {
        _pendingTokens = tokens;
        gameObject.SetActive(true);

        PopulateContent(tokens);
        AnimateIn(tokens);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    void PopulateContent(int tokens)
    {
        var game = NeuralIncGame.Instance;

        yieldTxt.text    = $"+{tokens}";
        yieldTxt.color   = NeuralIncColors.Reward;

        eulogyTxt.text   = $"\"Run #{game.ResearchTokens + 1} reached " +
                           $"{NumberFormatter.Format(game.TotalHistoricalCycles)} cycles. " +
                           $"The model you built is laid to rest. Its lessons remain.\"";

        runSummaryTxt.text = $"Tap level {game.TapLevel}  ·  " +
                             $"Best CPS {NumberFormatter.Format(game.GetTotalCps())} / s";

        goneColumnTxt.text =
            "RESETS ON RESTART\n" +
            "• Cycles\n" +
            "• All producers\n" +
            "• Tap level\n" +
            "• Alignment 100%\n" +
            "• Capacity 0%";

        keptColumnTxt.text =
            "CARRIES OVER\n" +
            "• Research Tokens\n" +
            "• Permanent upgrades\n" +
            "• Run statistics\n" +
            "• Cosmetics\n" +
            $"• +{tokens} new tokens";
    }

    void AnimateIn(int tokens)
    {
        screenGroup.alpha = 0f;
        screenGroup.DOFade(1f, 0.4f).SetEase(Ease.OutQuad);

        yieldTxt.transform.localScale = Vector3.one * 0.5f;
        yieldTxt.transform.DOScale(1f, 0.6f).SetEase(Ease.OutBack).SetDelay(0.3f);

        // Yield number counts up
        yieldTxt.text = "+0";
        DOTween.To(() => 0, v => yieldTxt.text = $"+{v}", tokens, 1.2f)
               .SetEase(Ease.OutExpo)
               .SetDelay(0.4f);
    }

    void OnConfirm()
    {
        confirmButton.interactable = false;

        // Prestige confirm sequence (2.0s total)
        DOTween.Sequence()
            // Iris rotates once
            .Append(irisHero.DORotate(Vector3.forward * 360f, 1.0f, RotateMode.FastBeyond360)
                .SetEase(Ease.InOutSine))
            // Fade out
            .Append(screenGroup.DOFade(0f, 0.4f).SetEase(Ease.InOutQuad))
            .OnComplete(() =>
            {
                NeuralIncGame.Instance.ConfirmPrestige();
                confirmButton.interactable = true;
                gameObject.SetActive(false);
            });
    }
}
