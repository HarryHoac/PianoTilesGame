using UnityEngine;
using System;

public class Note : MonoBehaviour
{
    public int lane;
    public double hitTimeDSP;     // thời điểm nốt CHẠM line
    public bool hasBeenHit;

    private float spawnY, judgeY, travelTime, laneX;
    private float currentY;
    public float CurrentY => currentY;

    // gọi khi nốt rơi qua line mà chưa bấm
    public Action onMiss;

    public void Init(int laneIndex, double hitDSP, float spawnY, float judgeY, float travelTime, float laneX)
    {
        lane = laneIndex;
        hitTimeDSP = hitDSP;
        this.spawnY = spawnY;
        this.judgeY = judgeY;
        this.travelTime = travelTime;
        this.laneX = laneX;

        transform.position = new Vector3(laneX, spawnY, 0f);
        currentY = spawnY;
    }

    void Update()
    {
        double now = AudioSettings.dspTime;
        double tRemain = hitTimeDSP - now;
        float t = (float)(tRemain / travelTime);

        currentY = Mathf.LerpUnclamped(judgeY, spawnY, t);
        transform.position = new Vector3(laneX, currentY, 0f);

        // qua line 50ms mà chưa hit -> miss
        if (!hasBeenHit && now >= hitTimeDSP + 0.05f)
        {
            onMiss?.Invoke();
            Destroy(gameObject);
        }
    }

    public void OnHit()
    {
        hasBeenHit = true;
        Destroy(gameObject);
    }
}
