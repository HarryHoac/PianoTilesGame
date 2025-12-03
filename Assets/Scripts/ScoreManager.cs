using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("UI (TMP)")]
    public TMP_Text scoreText;
    public TMP_Text comboText;
    public TMP_Text accText;      // có thể bỏ trống nếu không dùng
    public TMP_Text judgeText;    // tùy chọn

    [Header("Điểm")]
    public int perfectScore = 1000;
    public int greatScore = 700;
    public int goodScore = 400;
    public int comboBonusPerStep = 5;

    private int _score, _combo, _maxCombo;
    private int _countPerfect, _countGreat, _countGood, _countMiss;

    public int Score => _score;
    public int Combo => _combo;
    public int MaxCombo => _maxCombo;
    public int CountPerfect => _countPerfect;
    public int CountGreat => _countGreat;
    public int CountGood => _countGood;
    public int CountMiss => _countMiss;
    public float AccuracyPercent
        => (_countPerfect + _countGreat + _countGood + _countMiss) > 0
           ? 100f * (_countPerfect + _countGreat + _countGood)
             / (_countPerfect + _countGreat + _countGood + _countMiss)
           : 0f;

    void Awake()
    {
        // Auto-find theo tên nếu quên kéo tay
        if (!scoreText) scoreText = GameObject.Find("ScoreText")?.GetComponent<TMP_Text>();
        if (!comboText) comboText = GameObject.Find("ComboText")?.GetComponent<TMP_Text>();
        if (!accText) accText = GameObject.Find("AccText")?.GetComponent<TMP_Text>();

        RefreshUI();
    }

    public void ResetAll()
    {
        _score = _combo = _maxCombo = 0;
        _countPerfect = _countGreat = _countGood = _countMiss = 0;
        RefreshUI();
    }

    public void RegisterHit(string judgement)
    {
        int add = 0;
        switch (judgement)
        {
            case "Perfect": add = perfectScore; _countPerfect++; break;
            case "Great": add = greatScore; _countGreat++; break;
            case "Good": add = goodScore; _countGood++; break;
            default: RegisterMiss(); return;
        }

        _combo++;
        if (_combo > _maxCombo) _maxCombo = _combo;
        add += _combo * comboBonusPerStep;
        _score += add;

        if (judgeText) judgeText.text = judgement;
        RefreshUI();
    }

    public void RegisterMiss()
    {
        _countMiss++;
        _combo = 0;
        if (judgeText) judgeText.text = "Miss";
        RefreshUI();
    }

    public void ForceRefresh() => RefreshUI();

    private void RefreshUI()
    {
        if (scoreText) scoreText.text = $"Score: {_score:N0}";
        if (comboText) comboText.text = _combo > 0 ? $"Combo: x{_combo}" : "Combo: x0";
        if (accText) accText.text = $"Acc: {AccuracyPercent:0.00}%";
    }
}
