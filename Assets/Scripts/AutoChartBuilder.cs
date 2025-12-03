using UnityEngine;
using System.Collections.Generic;

public static class AutoChartBuilder
{
    // Trả về danh sách thời điểm (tính bằng giây từ đầu bài) xuất hiện "đỉnh" năng lượng
    public static List<double> BuildAutoChart(AudioClip clip, float sens = 1.6f, float minGap = 0.25f)
    {
        var result = new List<double>();
        if (clip == null) return result;

        int channels = clip.channels;
        int freq = clip.frequency;
        float[] data = new float[clip.samples * channels];
        clip.GetData(data, 0);

        // Trộn mono
        float[] mono = new float[clip.samples];
        for (int i = 0, j = 0; i < data.Length; i += channels, j++)
        {
            float sum = 0f;
            for (int c = 0; c < channels; c++) sum += data[i + c];
            mono[j] = sum / channels;
        }

        // RMS theo khung (frame)
        int frameSize = 1024;
        int hop = 512;
        List<float> rms = new List<float>();
        for (int i = 0; i + frameSize < mono.Length; i += hop)
        {
            double acc = 0;
            for (int n = 0; n < frameSize; n++)
                acc += mono[i + n] * mono[i + n];
            rms.Add(Mathf.Sqrt((float)(acc / frameSize)));
        }

        // Bắt đỉnh cục bộ vượt ngưỡng động
        double last = -999;
        for (int i = 2; i < rms.Count - 2; i++)
        {
            float avg = (rms[i - 2] + rms[i - 1] + rms[i] + rms[i + 1] + rms[i + 2]) / 5f;
            float threshold = avg * sens;

            bool peak = rms[i] > rms[i - 1] && rms[i] > rms[i + 1] && rms[i] > threshold;
            if (!peak) continue;

            double t = (i * hop) / (double)freq;   // thời gian (giây)
            if (t - last > minGap)
            {
                result.Add(t);
                last = t;
            }
        }

        return result;
    }
}
