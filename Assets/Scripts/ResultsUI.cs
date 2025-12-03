// Assets/Scripts/ResultsUI.cs
using UnityEngine;
using TMPro;

public class ResultsUI : MonoBehaviour
{
    [Header("Texts")]
    public TMP_Text rScoreText;
    public TMP_Text rMaxComboText;
    public TMP_Text rAccText;
    public TMP_Text rPerfectText;
    public TMP_Text rGreatText;
    public TMP_Text rGoodText;
    public TMP_Text rMissText;

    public void Show(ScoreManager s)
    {
        if (!s) return;

        if (rScoreText) rScoreText.text = $"Score: {s.Score:N0}";
        if (rMaxComboText) rMaxComboText.text = $"Max Combo: {s.MaxCombo}";
        if (rAccText) rAccText.text = $"Accuracy: {s.AccuracyPercent:0.00}%";
        if (rPerfectText) rPerfectText.text = $"Perfect: {s.CountPerfect}";
        if (rGreatText) rGreatText.text = $"Great: {s.CountGreat}";
        if (rGoodText) rGoodText.text = $"Good: {s.CountGood}";
        if (rMissText) rMissText.text = $"Miss: {s.CountMiss}";
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
