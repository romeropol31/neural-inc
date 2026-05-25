// Requires: DOTween, TextMeshPro
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// Iris-Pulse FAB. Spec: 132px diameter, ambient ring 2400ms loop,
/// normal tap 140ms scale, critical tap 320ms overshoot + flash.
/// </summary>
public class TapButtonView : MonoBehaviour, IPointerDownHandler
{
    /// <summary>Fired on every tap. Vector2 = screen position, bool = isCritical.</summary>
    public event Action<Vector2, bool> OnTapped;

    [Header("FAB")]
    public RectTransform fabTransform;      // the 132px circle

    [Header("Ambient Ring")]
    public Image ambientRing;               // child circle, scale 0.95 → 1.15, fade out

    [Header("Critical Flash")]
    public CanvasGroup criticalFlash;       // brief gold overlay, alpha 0 at rest

    [Header("Iris Glyph")]
    public RectTransform irisGlyph;         // SVG glyph, 74px (56% of 132)

    // Animation spec values
    const float NormalScaleDown  = 0.92f;
    const float CritScaleUp      = 1.08f;
    const float NormalDur        = 0.14f;   // 140ms
    const float CritDur          = 0.32f;   // 320ms
    const float RingDur          = 2.4f;    // 2400ms loop

    private Sequence _ringSeq;

    // ═════════════════════════════════════════════════════════════════════════

    void Start() => StartAmbientRing();

    public void OnPointerDown(PointerEventData evt)
    {
        bool isCritical = UnityEngine.Random.value < NeuralIncSettings.CriticalChance;
        PlayTapAnim(isCritical);
        OnTapped?.Invoke(evt.position, isCritical);
    }

    // ── Animations ───────────────────────────────────────────────────────────

    void StartAmbientRing()
    {
        _ringSeq?.Kill();
        ambientRing.transform.localScale = Vector3.one * 0.95f;
        SetImageAlpha(ambientRing, 0.3f);

        _ringSeq = DOTween.Sequence()
            .Append(ambientRing.transform.DOScale(1.15f, RingDur).SetEase(Ease.OutQuad))
            .Join(ambientRing.DOFade(0f, RingDur).SetEase(Ease.OutQuad))
            .OnComplete(() =>
            {
                ambientRing.transform.localScale = Vector3.one * 0.95f;
                SetImageAlpha(ambientRing, 0.3f);
            })
            .SetLoops(-1);
    }

    void PlayTapAnim(bool isCritical)
    {
        fabTransform.DOKill(false);

        if (isCritical)
        {
            // Scale up with overshoot, then spring back
            fabTransform.DOScale(CritScaleUp, CritDur * 0.4f).SetEase(Ease.OutBack)
                .OnComplete(() =>
                    fabTransform.DOScale(1f, CritDur * 0.6f).SetEase(Ease.OutElastic));

            // Brief gold flash
            criticalFlash.DOKill();
            criticalFlash.DOFade(0.6f, 0.08f)
                .OnComplete(() => criticalFlash.DOFade(0f, 0.24f));

            // Iris brief rotation nudge
            irisGlyph.DOKill();
            irisGlyph.DOPunchRotation(Vector3.forward * 12f, CritDur, 3, 0.5f);
        }
        else
        {
            // Press down then spring back
            fabTransform.DOScale(NormalScaleDown, NormalDur * 0.5f).SetEase(Ease.InQuad)
                .OnComplete(() =>
                    fabTransform.DOScale(1f, NormalDur * 0.5f).SetEase(Ease.OutBack));
        }
    }

    static void SetImageAlpha(Image img, float a)
    {
        Color c = img.color;
        c.a = a;
        img.color = c;
    }

    void OnDestroy() => _ringSeq?.Kill();
}
