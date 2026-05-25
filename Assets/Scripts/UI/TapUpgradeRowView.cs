// Requires: DOTween, TextMeshPro
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Tap Power upgrade row. Sits above Raspberry Pi in the list.
/// Violet trim distinguishes it from producer rows (no green).
/// Spec: 35px height, 2px left stripe brand color with glow.
/// </summary>
public class TapUpgradeRowView : MonoBehaviour
{
    public event Action OnBuyTap;

    [Header("Labels")]
    public TextMeshProUGUI levelTxt;    // Mono 7px 700, "LV N"
    public TextMeshProUGUI rateTxt;     // Mono 7px, "+N / tap"
    public TextMeshProUGUI costTxt;     // Mono 8px 500, "▲ cost"

    [Header("Progress Bar")]
    public Image powerBarFill;          // brand color, 1.5px height

    [Header("Buy Button")]
    public Button          buyButton;
    public Image           buyBtnBg;
    public Image           buyBtnBorder;

    [Header("Row Styling")]
    public Image leftStripe;            // 2px, brand color

    void Awake()
    {
        leftStripe.color = NeuralIncColors.Brand;
        buyButton.onClick.AddListener(() => OnBuyTap?.Invoke());
    }

    public void Refresh(int level, double nextCost, double tapValue, double cycles)
    {
        levelTxt.text = $"LV {level}";
        rateTxt.text  = $"+{NumberFormatter.Format(tapValue)} / tap";

        bool canAfford = cycles >= nextCost;
        costTxt.text   = $"▲ {NumberFormatter.Format(nextCost)}";
        costTxt.color  = canAfford ? NeuralIncColors.Brand : NeuralIncColors.Ink3;

        buyBtnBg.color     = NeuralIncColors.WithAlpha(NeuralIncColors.Brand, canAfford ? 0.12f : 0.04f);
        buyBtnBorder.color = NeuralIncColors.WithAlpha(NeuralIncColors.Brand, canAfford ? 1.0f  : 0.25f);

        // Progress bar: cycles through visual fill every 5 levels
        powerBarFill.fillAmount = (level % 5) / 5f;
        powerBarFill.color      = NeuralIncColors.Brand;
    }
}
