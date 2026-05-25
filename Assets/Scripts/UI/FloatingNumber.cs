// Requires: DOTween, TextMeshPro
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Spawned at tap position. Rises and fades.
/// Spec: normal +N aqua 18px 600, rises 36px over 600ms easeOutQuart.
///       critical +N gold 26px 700, rises 64px over 900ms easeOutExpo.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class FloatingNumber : MonoBehaviour
{
    public TextMeshProUGUI label;

    public void Play(Vector2 localPos, double amount, bool isCritical)
    {
        var rt  = (RectTransform)transform;
        var cg  = GetComponent<CanvasGroup>();

        float xJitter   = Random.Range(-4f, 4f);
        rt.anchoredPosition = localPos + new Vector2(xJitter, 0);

        label.text      = $"+{NumberFormatter.Format(amount)}";
        label.fontSize  = isCritical ? 26 : 18;
        label.fontStyle = isCritical ? FontStyles.Bold : FontStyles.Normal;
        label.color     = isCritical ? NeuralIncColors.Reward : NeuralIncColors.Currency;
        cg.alpha        = 1f;

        float rise = isCritical ? 64f : 36f;
        float dur  = isCritical ? 0.9f : 0.6f;
        Ease  ease = isCritical ? Ease.OutExpo : Ease.OutQuart;

        rt.DOAnchorPosY(rt.anchoredPosition.y + rise, dur).SetEase(ease);

        // Fade starts at 30% through the animation
        cg.DOFade(0f, dur * 0.7f)
          .SetDelay(dur * 0.3f)
          .OnComplete(() => Destroy(gameObject));

        // Critical: brief shake at apex
        if (isCritical)
            rt.DOPunchPosition(Vector3.right * 3f, 0.15f, 3, 0.5f).SetDelay(dur * 0.6f);
    }
}
