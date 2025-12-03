using System;
using System.Collections.Generic;

[Serializable]
public class NoteData
{
    public double time;  // thời điểm (giây) mà tâm nốt phải chạm JudgeLine
    public int lane;     // 0..3
}

[Serializable]
public class SongData
{
    public string songName;
    public double bpm;       // nhịp bài hát
    public double offset;    // thời gian "dẫn" trước khi nhạc phát (để đồng bộ), ví dụ 1.0
    public List<NoteData> notes; // có thể để rỗng → auto sinh theo BPM
}
