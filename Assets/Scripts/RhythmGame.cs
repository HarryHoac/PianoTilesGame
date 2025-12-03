using System.Collections.Generic;
using UnityEngine;

public class RhythmGame : MonoBehaviour
{
    [Header("Refs")]
    public AudioSource audioSrc;
    public GameObject notePrefab;
    public JudgeLine judgeLine;
    public ScoreManager score;

    [Header("Movement")]
    public float noteTravelTime = 2f;
    public float spawnY = 5f;
    public float judgeY = -2f;

    [Header("Lanes")]
    public Transform lanesParent;
    public Transform[] laneAnchors;

    [Header("Click Settings")]
    public float laneHalfWidth = 0.6f;
    public bool useSpatialCheck = true;
    public float spatialWindow = 0.35f;

    [Header("Chart từ BPM")]
    public float defaultBPM = 120f;
    public int subdivision = 1;
    public double globalOffset = 0.0;

    [System.Serializable]
    public class SongInfo
    {
        public string songName;
        public float bpm = 120f;
        public int subdivision = 1;
        public double offset = 0;
    }
    public List<SongInfo> songInfos = new();

    private readonly List<(double hitDsp, int lane)> chart = new();
    private int nextSpawnIdx;
    private double songStartDsp;
    private bool playing;
    private bool paused;

    // Lưu bài gần nhất để Retry
    private string _lastSongName = null;

    public bool IsPlaying => playing;

    // ======== PAUSE/RESUME “THẬT” ========
    public void SetPaused(bool on)
    {
        paused = on;
        if (audioSrc)
        {
            if (on) audioSrc.Pause();
            else audioSrc.UnPause();
        }
        // Vì Update() return khi paused=true nên vòng spawn sẽ dừng.
    }

    void Awake()
    {
        if (!audioSrc) audioSrc = GetComponent<AudioSource>();
        if (!score) score = UFind.First<ScoreManager>();
        if (!judgeLine) judgeLine = UFind.First<JudgeLine>();

        if (lanesParent != null && (laneAnchors == null || laneAnchors.Length == 0))
        {
            var list = new List<Transform>();
            foreach (Transform c in lanesParent) list.Add(c);
            list.Sort((a, b) => a.position.x.CompareTo(b.position.x)); // trái -> phải
            laneAnchors = list.ToArray();
        }
    }

    // ======== WRAPPER tiện cho GameFlow / Dropdown ========
    public void StartSongFromDropdownIndex(int index)
    {
        string name = null;
        if (songInfos != null && songInfos.Count > 0)
        {
            index = Mathf.Clamp(index, 0, songInfos.Count - 1);
            name = songInfos[index]?.songName;
        }
        // fallback: nếu danh sách rỗng, thử lấy clip “CID”, “song1”… theo Resource
        if (string.IsNullOrEmpty(name)) name = "CID";
        StartSong(name);
    }

    public void RestartLastSong()
    {
        if (!string.IsNullOrEmpty(_lastSongName))
            StartSong(_lastSongName);
        else if (songInfos != null && songInfos.Count > 0)
            StartSong(songInfos[0].songName);
    }

    public void StopAndCleanup()
    {
        StopSong(); // tái dùng hàm sẵn có
    }

    // ======== START BÀI THEO TÊN (giữ nguyên core của bạn) ========
    public void StartSong(string songName)
    {
        CleanupNotes();
        score?.ResetAll();
        score?.ForceRefresh();

        var clip = Resources.Load<AudioClip>("Audio/" + songName);
        if (!clip) { Debug.LogError("Không tìm thấy AudioClip: " + songName); return; }

        var info = FindSongInfo(songName);
        float bpm = info != null ? info.bpm : defaultBPM;
        int sub = info != null && info.subdivision > 0 ? info.subdivision : Mathf.Max(1, subdivision);
        double off = globalOffset + (info != null ? info.offset : 0.0);

        if (laneAnchors == null || laneAnchors.Length == 0)
        {
            Debug.LogError("laneAnchors chưa được gán!");
            return;
        }

        songStartDsp = AudioSettings.dspTime + 0.30;
        audioSrc.clip = clip;
        audioSrc.PlayScheduled(songStartDsp);

        BuildChartFromBPM(clip.length, bpm, sub, off);
        nextSpawnIdx = 0;
        playing = true;
        paused = false;
        _lastSongName = songName;

        Debug.Log($"StartSong '{songName}' | BPM={bpm} Sub={sub} Offset={off:F3} Notes={chart.Count}");
    }

    void Update()
    {
        if (!playing || audioSrc.clip == null || paused) return;

        double now = AudioSettings.dspTime;

        // Spawn theo lịch (dựa DSP time nên không phụ thuộc Time.timeScale)
        while (nextSpawnIdx < chart.Count)
        {
            var (hitDsp, lane) = chart[nextSpawnIdx];
            if (now + noteTravelTime >= hitDsp)
            {
                SpawnNote(lane, hitDsp);
                nextSpawnIdx++;
            }
            else break;
        }

        // Click trái để đánh
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            int lane = GetLaneFromClick(world.x);
            if (lane >= 0) TryHit(lane, now);
        }

        // Hết bài
        if (!audioSrc.isPlaying && now > songStartDsp + audioSrc.clip.length + 0.25f)
            playing = false;
    }

    private int GetLaneFromClick(float clickX)
    {
        if (laneAnchors == null || laneAnchors.Length == 0) return -1;
        int lane = -1; float min = Mathf.Infinity;
        for (int i = 0; i < laneAnchors.Length; i++)
        {
            float dist = Mathf.Abs(clickX - laneAnchors[i].position.x);
            if (dist < min) { min = dist; lane = i; }
        }
        return (min <= laneHalfWidth) ? lane : -1;
    }

    private void TryHit(int lane, double pressDsp)
    {
        Note best = null; double bestDt = 999;
        foreach (var n in UFind.All<Note>())
        {
            if (n.lane != lane || n.hasBeenHit) continue;
            if (useSpatialCheck && Mathf.Abs(n.CurrentY - judgeY) > spatialWindow) continue;

            double dt = System.Math.Abs(n.hitTimeDSP - pressDsp);
            if (dt < bestDt) { bestDt = dt; best = n; }
        }
        if (!best) return;

        string j = judgeLine ? judgeLine.GetJudgement(best.hitTimeDSP, pressDsp) : "Perfect";
        if (j != "Miss")
        {
            best.OnHit();
            score?.RegisterHit(j);
        }
    }

    private void BuildChartFromBPM(float clipLen, float bpm, int sub, double offset)
    {
        chart.Clear();
        double secPerBeat = 60.0 / Mathf.Max(1f, bpm);
        double step = secPerBeat / Mathf.Max(1, sub);
        double hit = songStartDsp + 1.0 + offset; // nốt đầu sau 1s

        while (hit - songStartDsp < clipLen)
        {
            chart.Add((hit, Random.Range(0, laneAnchors.Length)));
            hit += step;
        }
    }

    private SongInfo FindSongInfo(string songName)
    {
        if (songInfos == null) return null;
        foreach (var si in songInfos) if (si != null && si.songName == songName) return si;
        return null;
    }

    private void SpawnNote(int lane, double hitDsp)
    {
        if (!notePrefab) { Debug.LogError("Chưa gán Note Prefab!"); return; }
        if (laneAnchors == null || lane >= laneAnchors.Length) { Debug.LogError("laneAnchors chưa gán đủ!"); return; }

        float laneX = laneAnchors[lane].position.x;
        var go = Instantiate(notePrefab);
        var note = go.GetComponent<Note>();
        if (!note) { Debug.LogError("Note Prefab thiếu Note.cs"); return; }

        note.Init(lane, hitDsp, spawnY, judgeY, noteTravelTime, laneX);
        note.onMiss = () => score?.RegisterMiss();
    }

    public void StopSong()
    {
        if (audioSrc) audioSrc.Stop();
        playing = false;
        paused = false;
        CleanupNotes();
    }

    private void CleanupNotes()
    {
#if UNITY_2023_1_OR_NEWER
        var notes = Object.FindObjectsByType<Note>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
        var notes = Object.FindObjectsOfType<Note>(true);
#endif
        foreach (var n in notes) if (n) Destroy(n.gameObject);
    }
}
