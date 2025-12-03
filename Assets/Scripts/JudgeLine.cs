using UnityEngine;

public class JudgeLine : MonoBehaviour
{
    [Header("Timing windows (seconds)")]
    public double perfect = 0.12;
    public double great = 0.22;
    public double good = 0.30;

    public bool InWindow(double hitDsp, double pressDsp)
        => Mathf.Abs((float)(hitDsp - pressDsp)) <= (float)good;

    public string GetJudgement(double hitDsp, double pressDsp)
    {
        double dt = System.Math.Abs(hitDsp - pressDsp);
        if (dt <= perfect) return "Perfect";
        if (dt <= great) return "Great";
        if (dt <= good) return "Good";
        return "Miss";
    }
}
